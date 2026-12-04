namespace MusicFestivalManagement.WindowsForms
{
    partial class AddPerformerForm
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
            lblFee = new Label();
            nudFee = new NumericUpDown();
            lblGenres = new Label();
            clbGenres = new CheckedListBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudFee).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(23, 65);
            lblName.Name = "lblName";
            lblName.Size = new Size(76, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Full Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(105, 62);
            txtName.Name = "txtName";
            txtName.Size = new Size(465, 27);
            txtName.TabIndex = 1;
            // 
            // lblTelephone
            // 
            lblTelephone.AutoSize = true;
            lblTelephone.Location = new Point(23, 116);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(78, 20);
            lblTelephone.TabIndex = 2;
            lblTelephone.Text = "Telephone";
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(105, 116);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(465, 27);
            txtTelephone.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(23, 172);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(103, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(132, 169);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(438, 27);
            txtEmail.TabIndex = 5;
            // 
            // lblFee
            // 
            lblFee.AutoSize = true;
            lblFee.Location = new Point(23, 227);
            lblFee.Name = "lblFee";
            lblFee.Size = new Size(119, 20);
            lblFee.TabIndex = 6;
            lblFee.Text = "Performance Fee";
            // 
            // nudFee
            // 
            nudFee.DecimalPlaces = 2;
            nudFee.Location = new Point(148, 225);
            nudFee.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudFee.Name = "nudFee";
            nudFee.Size = new Size(422, 27);
            nudFee.TabIndex = 7;
            nudFee.ThousandsSeparator = true;
            // 
            // lblGenres
            // 
            lblGenres.AutoSize = true;
            lblGenres.Location = new Point(23, 279);
            lblGenres.Name = "lblGenres";
            lblGenres.Size = new Size(96, 20);
            lblGenres.TabIndex = 8;
            lblGenres.Text = "Music Genres";
            // 
            // clbGenres
            // 
            clbGenres.CheckOnClick = true;
            clbGenres.FormattingEnabled = true;
            clbGenres.Location = new Point(132, 279);
            clbGenres.Name = "clbGenres";
            clbGenres.Size = new Size(350, 92);
            clbGenres.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(451, 453);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(119, 29);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save Performer";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(351, 453);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AddPerformerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 503);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(clbGenres);
            Controls.Add(lblGenres);
            Controls.Add(nudFee);
            Controls.Add(lblFee);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtTelephone);
            Controls.Add(lblTelephone);
            Controls.Add(txtName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AddPerformerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Performer";
            ((System.ComponentModel.ISupportInitialize)nudFee).EndInit();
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
        private Label lblFee;
        private NumericUpDown nudFee;
        private Label lblGenres;
        private CheckedListBox clbGenres;
        private Button btnSave;
        private Button btnCancel;
    }
}