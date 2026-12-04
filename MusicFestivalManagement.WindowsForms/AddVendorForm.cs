
using System;
using System.Linq;
using System.Windows.Forms;
using MusicFestivalManagement.BusinessLogic.Services;
using MusicFestivalManagement.Data.Models;

namespace MusicFestivalManagement.WindowsForms
{
    public partial class AddVendorForm : Form
    {
        private readonly PersonService _personService = new();
        private bool _isSaving;
        private readonly Vendor? _editingVendor;

        public AddVendorForm()
        {
            InitializeComponent();

            // Register form and button events.
            Shown += AddVendorForm_Shown;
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
        // Opens an existing vendor for editing.
        public AddVendorForm(Vendor vendor) : this()
        {
            _editingVendor = vendor;

            Text = "Edit Vendor - ID: " + vendor.PersonID;
            btnSave.Text = "Save Changes";

            txtName.Text = vendor.Name;
            txtTelephone.Text = vendor.Telephone;
            txtEmail.Text = vendor.Email;
            txtVendorName.Text = vendor.VendorName;
        }
        // Load product categories from SQL Server.
        private async void AddVendorForm_Shown(
            object? sender, EventArgs e)
        {
            btnSave.Enabled = false;

            try
            {
                var categories =
                    await _personService.GetAvailableCategoriesAsync();

                if (IsDisposed)
                    return;

                clbCategories.Items.Clear();

                foreach (string category in categories)
                {
                    clbCategories.Items.Add(
                        category,
                        _editingVendor?.ProductCategories.Contains(category) == true);
                }

                btnSave.Enabled = true;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show(
                        "Cannot load product categories:\n" +
                        ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // Validate and save vendor information.
        private async void btnSave_Click(
            object? sender, EventArgs e)
        {
            if (_isSaving)
                return;

            _isSaving = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;

            try
            {
                var selectedCategories =
                    clbCategories.CheckedItems
                        .Cast<string>()
                        .ToList();

                int newPersonId =
                    await _personService.SaveVendorAsync(
                        txtName.Text,
                        txtTelephone.Text,
                        txtEmail.Text,
                        txtVendorName.Text,
                        selectedCategories,
                        _editingVendor?.PersonID);

                MessageBox.Show(
                    (_editingVendor == null
                        ? "Vendor saved successfully!\n"
                        : "Changes saved successfully!\n") +
                        "Person ID: " + newPersonId,
                        "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _isSaving = false;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot Save Vendor",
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
