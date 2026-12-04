
using System;
using System.Linq;
using System.Windows.Forms;
using MusicFestivalManagement.BusinessLogic.Services;
using MusicFestivalManagement.Data.Models;

namespace MusicFestivalManagement.WindowsForms
{
    public partial class AddPerformerForm : Form
    {
        private readonly PersonService _personService = new();
        private readonly Performer? _editingPerformer;

        public AddPerformerForm()
        {
            InitializeComponent();

            // Load genres from SQL Server when the form opens.
            Shown += AddPerformerForm_Shown;

            // Register the Save and Cancel button events.
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }
        // Opens the form in edit mode.
        public AddPerformerForm(Performer performer) : this()
        {
            _editingPerformer = performer;

            Text = "Edit Performer - ID: " + performer.PersonID;
            btnSave.Text = "Save Changes";

            // Display existing information.
            txtName.Text = performer.Name;
            txtTelephone.Text = performer.Telephone;
            txtEmail.Text = performer.Email;

            nudFee.Maximum = 9999999999.99m;
            nudFee.Value = performer.Fee;
        }

        // Loads available music genres.
        private async void AddPerformerForm_Shown(
            object? sender, EventArgs e)
        {
            try
            {
                var genres =
                    await _personService.GetAvailableGenresAsync();

                clbGenres.Items.Clear();

                foreach (string genre in genres)
                {
                    clbGenres.Items.Add(
                        genre,
                        _editingPerformer?.Genres.Contains(genre) == true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cannot load music genres:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Saves a new performer.
        private async void btnSave_Click(
            object? sender, EventArgs e)
        {
            // Prevent repeated clicks during saving.
            btnSave.Enabled = false;

            try
            {
                var selectedGenres = clbGenres.CheckedItems
                    .Cast<string>()
                    .ToList();

                // Call the business layer to validate and save.
                int newPersonId =
                    await _personService.SavePerformerAsync(
                        txtName.Text,
                        txtTelephone.Text,
                        txtEmail.Text,
                        nudFee.Value,
                        selectedGenres,
                        _editingPerformer?.PersonID);

                MessageBox.Show(
                    (_editingPerformer == null
                        ? "Performer saved successfully!\n"
                        : "Changes saved successfully!\n") +
                        "Person ID: " + newPersonId,
                        "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Tell the main form that saving succeeded.
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot Save Performer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        // Closes the form without saving.
        private void btnCancel_Click(
            object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
