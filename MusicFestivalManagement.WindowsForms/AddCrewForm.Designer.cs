namespace MusicFestivalManagement.WindowsForms
{
    partial class AddCrewForm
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
            lblHourlyRate = new Label();
            nudHourlyRate = new NumericUpDown();
            lblEmploymentType = new Label();
            cboEmploymentType = new ComboBox();
            lblWeeklyHours = new Label();
            nudWeeklyHours = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudHourlyRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWeeklyHours).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(25, 34);
            lblName.Name = "lblName";
            lblName.Size = new Size(76, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Full Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(107, 31);
            txtName.Name = "txtName";
            txtName.Size = new Size(463, 27);
            txtName.TabIndex = 1;
            // 
            // lblTelephone
            // 
            lblTelephone.AutoSize = true;
            lblTelephone.Location = new Point(25, 82);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(78, 20);
            lblTelephone.TabIndex = 2;
            lblTelephone.Text = "Telephone";
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(107, 79);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(463, 27);
            txtTelephone.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(25, 134);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(103, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(134, 131);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(436, 27);
            txtEmail.TabIndex = 5;
            // 
            // lblHourlyRate
            // 
            lblHourlyRate.AutoSize = true;
            lblHourlyRate.Location = new Point(25, 187);
            lblHourlyRate.Name = "lblHourlyRate";
            lblHourlyRate.Size = new Size(87, 20);
            lblHourlyRate.TabIndex = 6;
            lblHourlyRate.Text = "Hourly Rate";
            // 
            // nudHourlyRate
            // 
            nudHourlyRate.DecimalPlaces = 2;
            nudHourlyRate.Location = new Point(118, 185);
            nudHourlyRate.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudHourlyRate.Name = "nudHourlyRate";
            nudHourlyRate.Size = new Size(452, 27);
            nudHourlyRate.TabIndex = 7;
            nudHourlyRate.ThousandsSeparator = true;
            // 
            // lblEmploymentType
            // 
            lblEmploymentType.AutoSize = true;
            lblEmploymentType.Location = new Point(25, 244);
            lblEmploymentType.Name = "lblEmploymentType";
            lblEmploymentType.Size = new Size(128, 20);
            lblEmploymentType.TabIndex = 8;
            lblEmploymentType.Text = "Employment Type";
            // 
            // cboEmploymentType
            // 
            cboEmploymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmploymentType.FormattingEnabled = true;
            cboEmploymentType.Items.AddRange(new object[] { "FullTime", "", "PartTime" });
            cboEmploymentType.Location = new Point(159, 241);
            cboEmploymentType.Name = "cboEmploymentType";
            cboEmploymentType.Size = new Size(411, 28);
            cboEmploymentType.TabIndex = 9;
            // 
            // lblWeeklyHours
            // 
            lblWeeklyHours.AutoSize = true;
            lblWeeklyHours.Location = new Point(26, 302);
            lblWeeklyHours.Name = "lblWeeklyHours";
            lblWeeklyHours.Size = new Size(99, 20);
            lblWeeklyHours.TabIndex = 10;
            lblWeeklyHours.Text = "Weekly Hours";
            // 
            // nudWeeklyHours
            // 
            nudWeeklyHours.Location = new Point(131, 300);
            nudWeeklyHours.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            nudWeeklyHours.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudWeeklyHours.Name = "nudWeeklyHours";
            nudWeeklyHours.Size = new Size(439, 27);
            nudWeeklyHours.TabIndex = 11;
            nudWeeklyHours.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // btnSave
            // 
            btnSave.Location = new Point(476, 389);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save Crew";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(376, 389);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AddCrewForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 503);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(nudWeeklyHours);
            Controls.Add(lblWeeklyHours);
            Controls.Add(cboEmploymentType);
            Controls.Add(lblEmploymentType);
            Controls.Add(nudHourlyRate);
            Controls.Add(lblHourlyRate);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtTelephone);
            Controls.Add(lblTelephone);
            Controls.Add(txtName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AddCrewForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Crew Member";
            ((System.ComponentModel.ISupportInitialize)nudHourlyRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWeeklyHours).EndInit();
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
        private Label lblHourlyRate;
        private NumericUpDown nudHourlyRate;
        private Label lblEmploymentType;
        private ComboBox cboEmploymentType;
        private Label lblWeeklyHours;
        private NumericUpDown nudWeeklyHours;
        private Button btnSave;
        private Button btnCancel;
    }
}