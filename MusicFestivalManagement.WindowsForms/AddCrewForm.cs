
using System;
using System.Windows.Forms;
using MusicFestivalManagement.BusinessLogic.Services;
using MusicFestivalManagement.Data.Models;

namespace MusicFestivalManagement.WindowsForms
{
    public partial class AddCrewForm : Form
    {
        private readonly PersonService _personService = new();

        private bool _isSaving;
        private readonly Crew? _editingCrew;

        public AddCrewForm()
        {
            InitializeComponent();

            // Set the default employment type.
            cboEmploymentType.SelectedItem = "FullTime";

            // Register button events.
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

            // Prevent closing while saving.
            FormClosing += (sender, e) =>
            {
                if (_isSaving)
                {
                    e.Cancel = true;
                }
            };
        }
        // Opens an existing crew member for editing.
        public AddCrewForm(Crew crew) : this()
        {
            _editingCrew = crew;

            Text = "Edit Crew - ID: " + crew.PersonID;
            btnSave.Text = "Save Changes";

            txtName.Text = crew.Name;
            txtTelephone.Text = crew.Telephone;
            txtEmail.Text = crew.Email;

            nudHourlyRate.Maximum = 99999999.99m;
            nudHourlyRate.Value = crew.HourlyRate;

            cboEmploymentType.SelectedItem =
                crew.EmploymentType;

            nudWeeklyHours.Value = crew.WeeklyHours;
        }
        // Validates and saves crew information.
        private async void btnSave_Click(
            object? sender, EventArgs e)
        {
            _isSaving = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;

            try
            {
                string employmentType =
                    cboEmploymentType.SelectedItem?.ToString()
                    ?? string.Empty;

                int newPersonId =
                    await _personService.SaveCrewAsync(
                        txtName.Text,
                        txtTelephone.Text,
                        txtEmail.Text,
                        nudHourlyRate.Value,
                        employmentType,
                        (int)nudWeeklyHours.Value,
                        _editingCrew?.PersonID);

                MessageBox.Show(
                    (_editingCrew == null
                        ? "Crew member saved successfully!\n"
                           : "Changes saved successfully!\n") +
                            "Person ID: " + newPersonId,
                            "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _isSaving = false;

                // Notify the main form that saving succeeded.
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot Save Crew",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                _isSaving = false;

                if (!IsDisposed)
                {
                    btnSave.Enabled = true;
                    btnCancel.Enabled = true;
                }
            }
        }

        // Close without saving.
        private void btnCancel_Click(
            object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}