
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using MusicFestivalManagement.BusinessLogic.Services;
using MusicFestivalManagement.Data.Models;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Drawing;

namespace MusicFestivalManagement.WindowsForms
{
    public partial class MainForm : Form
    {
        private readonly PersonService _personService = new();

        public MainForm()
        {
            InitializeComponent();
            ApplyModernStyle();

            dgvPersons.CellClick += dgvPersons_CellClick;
            cboSort.SelectedIndex = 0;
            cboSort.SelectedIndexChanged +=
                async (sender, e) => await LoadPersonsAsync();

            Text = "Music Festival Management";

            // Select All Records when the form starts.
            if (cboRoleFilter.Items.Count > 0)
            {
                cboRoleFilter.SelectedIndex = 0;
            }

            // Register events.
            Shown += Form1_Shown;
            cboRoleFilter.SelectedIndexChanged +=
                cboRoleFilter_SelectedIndexChanged;
        }

        // Loads records when the form first appears.
        private async void Form1_Shown(
            object? sender, EventArgs e)
        {
            await LoadPersonsAsync();
        }

        // Reloads records when the selected role changes.
        private async void cboRoleFilter_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            await LoadPersonsAsync();
        }

        private async Task LoadPersonsAsync()
        {
            try
            {
                // Retrieve the selected filter and search options.
                string selectedRole =
                    cboRoleFilter.SelectedItem?.ToString()
                    ?? "All Records";

                string keyword = txtSearch.Text;

                string sortBy =
                    cboSort.SelectedItem?.ToString()
                    ?? "ID Ascending";

                // Retrieve filtered and sorted records.
                dgvPersons.DataSource =
                    await _personService.SearchPersonsAsync(
                        selectedRole,
                        keyword,
                        sortBy);

                if (dgvPersons.Columns["PersonID"] is DataGridViewColumn idColumn)
                    idColumn.FillWeight = 65;
                if (dgvPersons.Columns["Name"] is DataGridViewColumn nameColumn)
                    nameColumn.FillWeight = 150;
                if (dgvPersons.Columns["Telephone"] is DataGridViewColumn phoneColumn)
                    phoneColumn.FillWeight = 100;
                if (dgvPersons.Columns["Email"] is DataGridViewColumn emailColumn)
                    emailColumn.FillWeight = 200;
                if (dgvPersons.Columns["Role"] is DataGridViewColumn roleColumn)
                    roleColumn.FillWeight = 85;
                dgvPersons.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cannot load records:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private async void btnAddPerformer_Click(object sender, EventArgs e)
        {
            using var addForm = new AddPerformerForm();

            // Open the performer registration form.
            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                // Refresh the DataGridView after saving.
                await LoadPersonsAsync();
            }
        }
        private async void btnAddCrew_Click(
            object sender, EventArgs e)
        {
            using var addForm = new AddCrewForm();

            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                await LoadPersonsAsync();
            }
        }
        private async void btnAddVendor_Click(
            object sender, EventArgs e)
        {
            using var addForm = new AddVendorForm();

            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                await LoadPersonsAsync();
            }
        }
        private async void btnEdit_Click(
            object sender, EventArgs e)
        {
            // Validate the PersonID.
            if (!int.TryParse(txtPersonID.Text, out int personId)
                || personId <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid Person ID.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            btnEdit.Enabled = false;

            try
            {
                // Retrieve existing information.
                var person =
                    await _personService.GetPersonByIdAsync(personId);

                if (person == null)
                {
                    MessageBox.Show(
                        "Person ID not found.",
                        "Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Open the appropriate form in edit mode.
                using Form editForm = person switch
                {
                    Performer performer =>
                        new AddPerformerForm(performer),

                    Crew crew =>
                        new AddCrewForm(crew),

                    Vendor vendor =>
                        new AddVendorForm(vendor),

                    _ => throw new InvalidOperationException(
                        "Unsupported person role.")
                };

                // Refresh the list after successful editing.
                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadPersonsAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot Edit Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnEdit.Enabled = true;
            }
        }
        private async void btnDelete_Click(
            object sender, EventArgs e)
        {
            // Validate the entered PersonID.
            if (!int.TryParse(txtPersonID.Text, out int personId)
                || personId <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid Person ID.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            btnDelete.Enabled = false;

            try
            {
                // Retrieve the person before deleting.
                var person =
                    await _personService.GetPersonByIdAsync(personId);

                if (person == null)
                {
                    MessageBox.Show(
                        "Person ID not found.",
                        "Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Ask the user to confirm the deletion.
                DialogResult confirmation = MessageBox.Show(
                    "Are you sure you want to delete this record?\n\n" +
                    "Person ID: " + person.PersonID + "\n" +
                    "Name: " + person.Name + "\n" +
                    "Role: " + person.Role + "\n\n" +
                    "This action cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirmation != DialogResult.Yes)
                {
                    return;
                }

                // Delete the record through the business layer.
                bool deleted =
                    await _personService.DeletePersonAsync(personId);

                if (deleted)
                {
                    MessageBox.Show(
                        "Record deleted successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtPersonID.Clear();

                    // Refresh the DataGridView.
                    await LoadPersonsAsync();
                }
                else
                {
                    MessageBox.Show(
                        "Person ID not found.",
                        "Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot Delete Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }
        private async void btnSearch_Click(
            object sender, EventArgs e)
        {
            await LoadPersonsAsync();
        }
        private async void btnExport_Click(
            object sender, EventArgs e)
        {
            // Retrieve the currently displayed records.
            if (dgvPersons.DataSource
                is not List<PersonListItem> persons
                || persons.Count == 0)
            {
                MessageBox.Show(
                    "There are no records to export.",
                    "Export CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Allow the user to choose the export location.
            using var dialog = new SaveFileDialog();

            dialog.Title = "Export Festival Records";
            dialog.Filter = "CSV Files (*.csv)|*.csv";
            dialog.FileName = "MusicFestivalRecords.csv";
            dialog.DefaultExt = "csv";
            dialog.AddExtension = true;
            dialog.OverwritePrompt = true;

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            btnExport.Enabled = false;

            try
            {
                // Generate CSV content through the business layer.
                string csv =
                    _personService.GenerateCsv(persons);

                // Save using UTF-8 encoding for Unicode support.
                await File.WriteAllTextAsync(
                    dialog.FileName,
                    csv,
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Records exported successfully!\n\n" +
                    "Total records: " + persons.Count,
                    "Export Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cannot export records:\n" + ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnExport.Enabled = true;
            }
        }

        private void ApplyModernStyle()
        {
            // Configure the main window.
            BackColor = Color.FromArgb(241, 245, 249);
            StartPosition = FormStartPosition.CenterScreen;

            ClientSize = new Size(1100, 600);
            MinimumSize = new Size(850, 500);

            // Resize the table to fit the window.
            dgvPersons.Left = 12;
            dgvPersons.Width = ClientSize.Width - 24;
            dgvPersons.Height =
                ClientSize.Height - dgvPersons.Top - 15;

            dgvPersons.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // Configure the DataGridView.
            dgvPersons.BackgroundColor = Color.White;
            dgvPersons.BorderStyle = BorderStyle.None;
            dgvPersons.RowHeadersVisible = false;
            dgvPersons.ReadOnly = true;
            dgvPersons.MultiSelect = false;
            dgvPersons.AllowUserToAddRows = false;
            dgvPersons.AllowUserToDeleteRows = false;

            dgvPersons.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPersons.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Style column headers.
            dgvPersons.EnableHeadersVisualStyles = false;

            dgvPersons.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            dgvPersons.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvPersons.ColumnHeadersDefaultCellStyle.Font =
                new Font(dgvPersons.Font, FontStyle.Bold);

            dgvPersons.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvPersons.ColumnHeadersHeight = 38;

            // Style table rows.
            dgvPersons.RowTemplate.Height = 32;

            dgvPersons.DefaultCellStyle.BackColor =
                Color.White;

            dgvPersons.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(241, 245, 249);

            dgvPersons.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvPersons.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            dgvPersons.GridColor =
                Color.FromArgb(226, 232, 240);

            // Apply consistent button colours.
            StyleButton(btnAddPerformer, Color.RoyalBlue);
            StyleButton(btnAddCrew, Color.RoyalBlue);
            StyleButton(btnAddVendor, Color.RoyalBlue);
            StyleButton(btnEdit, Color.RoyalBlue);
            StyleButton(btnDelete, Color.Firebrick);
            StyleButton(btnExport, Color.SeaGreen);
            StyleButton(btnSearch, Color.DarkSlateGray);
        }
        private void StyleButton(Button button, Color color)
        {
            button.UseVisualStyleBackColor = false;
            button.BackColor = color;
            button.ForeColor = Color.White;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.Cursor = Cursors.Hand;
        }
        private void dgvPersons_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on column headers.
            if (e.RowIndex < 0)
                return;

            // Retrieve the selected person.
            if (dgvPersons.Rows[e.RowIndex].DataBoundItem
                is PersonListItem person)
            {
                txtPersonID.Text = person.PersonID.ToString();
            }
        }
    }
}
