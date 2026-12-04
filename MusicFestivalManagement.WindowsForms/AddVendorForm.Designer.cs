namespace MusicFestivalManagement.WindowsForms
{
    partial class AddVendorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            lblTelephone = new Label();
            txtTelephone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblVendorName = new Label();
            txtVendorName = new TextBox();
            lblCategories = new Label();
            clbCategories = new CheckedListBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 46);
            lblName.Name = "lblName";
            lblName.Size = new Size(76, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Full Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(94, 43);
            txtName.Name = "txtName";
            txtName.Size = new Size(476, 27);
            txtName.TabIndex = 1;
            // 
            // lblTelephone
            // 
            lblTelephone.AutoSize = true;
            lblTelephone.Location = new Point(12, 103);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(78, 20);
            lblTelephone.TabIndex = 2;
            lblTelephone.Text = "Telephone";
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(94, 100);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(476, 27);
            txtTelephone.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 159);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(103, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(121, 156);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(449, 27);
            txtEmail.TabIndex = 5;
            // 
            // lblVendorName
            // 
            lblVendorName.AutoSize = true;
            lblVendorName.Location = new Point(12, 219);
            lblVendorName.Name = "lblVendorName";
            lblVendorName.Size = new Size(100, 20);
            lblVendorName.TabIndex = 6;
            lblVendorName.Text = "Vendor Name";
            // 
            // txtVendorName
            // 
            txtVendorName.Location = new Point(121, 216);
            txtVendorName.Name = "txtVendorName";
            txtVendorName.Size = new Size(449, 27);
            txtVendorName.TabIndex = 7;
            // 
            // lblCategories
            // 
            lblCategories.AutoSize = true;
            lblCategories.Location = new Point(12, 275);
            lblCategories.Name = "lblCategories";
            lblCategories.Size = new Size(135, 20);
            lblCategories.TabIndex = 8;
            lblCategories.Text = "Product Categories";
            // 
            // clbCategories
            // 
            clbCategories.CheckOnClick = true;
            clbCategories.FormattingEnabled = true;
            clbCategories.Location = new Point(153, 275);
            clbCategories.Name = "clbCategories";
            clbCategories.Size = new Size(350, 92);
            clbCategories.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(471, 430);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(99, 29);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save Vendor";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(371, 430);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AddVendorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 503);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(clbCategories);
            Controls.Add(lblCategories);
            Controls.Add(txtVendorName);
            Controls.Add(lblVendorName);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtTelephone);
            Controls.Add(lblTelephone);
            Controls.Add(txtName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AddVendorForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Vendor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblTelephone;
        private TextBox txtTelephone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblVendorName;
        private TextBox txtVendorName;
        private Label lblCategories;
        private CheckedListBox clbCategories;
        private Button btnSave;
        private Button btnCancel;
    }
}