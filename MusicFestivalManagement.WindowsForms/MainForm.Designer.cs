namespace MusicFestivalManagement.WindowsForms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvPersons = new DataGridView();
            cboRoleFilter = new ComboBox();
            label1 = new Label();
            btnAddPerformer = new Button();
            btnAddCrew = new Button();
            btnAddVendor = new Button();
            lblPersonID = new Label();
            txtPersonID = new TextBox();
            btnEdit = new Button();
            btnDelete = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            lblSort = new Label();
            cboSort = new ComboBox();
            btnExport = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPersons).BeginInit();
            SuspendLayout();
            // 
            // dgvPersons
            // 
            dgvPersons.AllowUserToAddRows = false;
            dgvPersons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersons.Location = new Point(0, 157);
            dgvPersons.Name = "dgvPersons";
            dgvPersons.ReadOnly = true;
            dgvPersons.RowHeadersWidth = 51;
            dgvPersons.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersons.Size = new Size(800, 450);
            dgvPersons.TabIndex = 0;
            // 
            // cboRoleFilter
            // 
            cboRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoleFilter.DropDownWidth = 180;
            cboRoleFilter.FormattingEnabled = true;
            cboRoleFilter.Items.AddRange(new object[] { "All Records", "Performer", "Crew", "Vendor" });
            cboRoleFilter.Location = new Point(127, 26);
            cboRoleFilter.Name = "cboRoleFilter";
            cboRoleFilter.Size = new Size(263, 28);
            cboRoleFilter.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 29);
            label1.Name = "label1";
            label1.Size = new Size(99, 20);
            label1.TabIndex = 2;
            label1.Text = "Filter by Role:";
            // 
            // btnAddPerformer
            // 
            btnAddPerformer.Location = new Point(396, 24);
            btnAddPerformer.Name = "btnAddPerformer";
            btnAddPerformer.Size = new Size(140, 30);
            btnAddPerformer.TabIndex = 3;
            btnAddPerformer.Text = "+ Add Performer";
            btnAddPerformer.UseVisualStyleBackColor = true;
            btnAddPerformer.Click += btnAddPerformer_Click;
            // 
            // btnAddCrew
            // 
            btnAddCrew.Location = new Point(542, 24);
            btnAddCrew.Name = "btnAddCrew";
            btnAddCrew.Size = new Size(120, 30);
            btnAddCrew.TabIndex = 4;
            btnAddCrew.Text = "+ Add Crew";
            btnAddCrew.UseVisualStyleBackColor = true;
            btnAddCrew.Click += btnAddCrew_Click;
            // 
            // btnAddVendor
            // 
            btnAddVendor.Location = new Point(668, 24);
            btnAddVendor.Name = "btnAddVendor";
            btnAddVendor.Size = new Size(120, 30);
            btnAddVendor.TabIndex = 5;
            btnAddVendor.Text = "+ Add Vendor";
            btnAddVendor.UseVisualStyleBackColor = true;
            btnAddVendor.Click += btnAddVendor_Click;
            // 
            // lblPersonID
            // 
            lblPersonID.AutoSize = true;
            lblPersonID.Location = new Point(22, 77);
            lblPersonID.Name = "lblPersonID";
            lblPersonID.Size = new Size(74, 20);
            lblPersonID.TabIndex = 6;
            lblPersonID.Text = "Person ID:";
            // 
            // txtPersonID
            // 
            txtPersonID.Location = new Point(102, 74);
            txtPersonID.Name = "txtPersonID";
            txtPersonID.Size = new Size(81, 27);
            txtPersonID.TabIndex = 7;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(189, 72);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 30);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Edit Record";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(315, 72);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 30);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete Record";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(22, 121);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(56, 20);
            lblSearch.TabIndex = 10;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(84, 118);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(306, 27);
            txtSearch.TabIndex = 11;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(396, 116);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(69, 30);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblSort
            // 
            lblSort.AutoSize = true;
            lblSort.Location = new Point(480, 121);
            lblSort.Name = "lblSort";
            lblSort.Size = new Size(39, 20);
            lblSort.TabIndex = 13;
            lblSort.Text = "Sort:";
            // 
            // cboSort
            // 
            cboSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSort.FormattingEnabled = true;
            cboSort.Items.AddRange(new object[] { "ID Ascending", "ID Descending", "Name A-Z", "Name Z-A", "Role" });
            cboSort.Location = new Point(525, 118);
            cboSort.Name = "cboSort";
            cboSort.Size = new Size(263, 28);
            cboSort.TabIndex = 14;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(441, 72);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(120, 30);
            btnExport.TabIndex = 15;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExport);
            Controls.Add(cboSort);
            Controls.Add(lblSort);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(txtPersonID);
            Controls.Add(lblPersonID);
            Controls.Add(btnAddVendor);
            Controls.Add(btnAddCrew);
            Controls.Add(btnAddPerformer);
            Controls.Add(label1);
            Controls.Add(cboRoleFilter);
            Controls.Add(dgvPersons);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvPersons).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPersons;
        private ComboBox cboRoleFilter;
        private Label label1;
        private Button btnAddPerformer;
        private Button btnAddCrew;
        private Button btnAddVendor;
        private Label lblPersonID;
        private TextBox txtPersonID;
        private Button btnEdit;
        private Button btnDelete;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblSort;
        private ComboBox cboSort;
        private Button btnExport;
    }
}
