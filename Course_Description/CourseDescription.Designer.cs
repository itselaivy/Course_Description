namespace Course_Description
{
    partial class CourseDescription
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.courseDescriptionDataSet = new Course_Description.CourseDescriptionDataSet();
            this.dataGV_CD = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.closeBtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.editDescBtn = new Guna.UI2.WinForms.Guna2Button();
            this.AddDescBtn = new Guna.UI2.WinForms.Guna2Button();
            this.deleteBtn = new Guna.UI2.WinForms.Guna2Button();
            this.sortByComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.courseDescTableAdapter = new Course_Description.CourseDescriptionDataSetTableAdapters.courseDescTableAdapter();
            this.exportAllBtn = new Guna.UI2.WinForms.Guna2Button();
            this.exportBtn = new Guna.UI2.WinForms.Guna2Button();
            this.Import = new Guna.UI2.WinForms.Guna2Button();
            this.searchBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.refreshBtn = new Guna.UI2.WinForms.Guna2Button();
            this.courseDescBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.courseDescriptionDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGV_CD)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.courseDescBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // courseDescriptionDataSet
            // 
            this.courseDescriptionDataSet.DataSetName = "CourseDescriptionDataSet";
            this.courseDescriptionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataGV_CD
            // 
            this.dataGV_CD.AllowUserToAddRows = false;
            this.dataGV_CD.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            this.dataGV_CD.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGV_CD.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGV_CD.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            this.dataGV_CD.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGV_CD.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGV_CD.ColumnHeadersHeight = 30;
            this.dataGV_CD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGV_CD.Location = new System.Drawing.Point(35, 110);
            this.dataGV_CD.Name = "dataGV_CD";
            this.dataGV_CD.ReadOnly = true;
            this.dataGV_CD.RowHeadersWidth = 51;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            this.dataGV_CD.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGV_CD.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dataGV_CD.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGV_CD.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dataGV_CD.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            this.dataGV_CD.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dataGV_CD.RowTemplate.Height = 24;
            this.dataGV_CD.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGV_CD.Size = new System.Drawing.Size(933, 481);
            this.dataGV_CD.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(341, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "Search";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(668, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 24);
            this.label2.TabIndex = 4;
            this.label2.Text = "Sort By: ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // closeBtn
            // 
            this.closeBtn.BackColor = System.Drawing.Color.Silver;
            this.closeBtn.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.closeBtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closeBtn.Location = new System.Drawing.Point(880, 5);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.Size = new System.Drawing.Size(85, 46);
            this.closeBtn.TabIndex = 10;
            this.closeBtn.Text = "Close";
            this.closeBtn.UseVisualStyleBackColor = false;
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.editDescBtn);
            this.panel1.Controls.Add(this.AddDescBtn);
            this.panel1.Controls.Add(this.deleteBtn);
            this.panel1.Controls.Add(this.closeBtn);
            this.panel1.Location = new System.Drawing.Point(3, 609);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(978, 58);
            this.panel1.TabIndex = 11;
            // 
            // editDescBtn
            // 
            this.editDescBtn.BorderColor = System.Drawing.Color.DarkGray;
            this.editDescBtn.BorderRadius = 3;
            this.editDescBtn.BorderThickness = 1;
            this.editDescBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.editDescBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.editDescBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.editDescBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.editDescBtn.FillColor = System.Drawing.SystemColors.Info;
            this.editDescBtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.editDescBtn.ForeColor = System.Drawing.Color.Black;
            this.editDescBtn.Location = new System.Drawing.Point(275, 5);
            this.editDescBtn.Name = "editDescBtn";
            this.editDescBtn.Size = new System.Drawing.Size(81, 46);
            this.editDescBtn.TabIndex = 16;
            this.editDescBtn.Text = "Edit";
            this.editDescBtn.Click += new System.EventHandler(this.editDescBtn_Click);
            // 
            // AddDescBtn
            // 
            this.AddDescBtn.BorderColor = System.Drawing.Color.DarkGray;
            this.AddDescBtn.BorderRadius = 3;
            this.AddDescBtn.BorderThickness = 1;
            this.AddDescBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AddDescBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AddDescBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AddDescBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AddDescBtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddDescBtn.ForeColor = System.Drawing.Color.White;
            this.AddDescBtn.Location = new System.Drawing.Point(31, 5);
            this.AddDescBtn.Name = "AddDescBtn";
            this.AddDescBtn.Size = new System.Drawing.Size(85, 46);
            this.AddDescBtn.TabIndex = 15;
            this.AddDescBtn.Text = "Add";
            this.AddDescBtn.Click += new System.EventHandler(this.AddDescBtn_Click);
            // 
            // deleteBtn
            // 
            this.deleteBtn.BorderColor = System.Drawing.Color.DarkGray;
            this.deleteBtn.BorderRadius = 3;
            this.deleteBtn.BorderThickness = 1;
            this.deleteBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.deleteBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.deleteBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.deleteBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.deleteBtn.FillColor = System.Drawing.Color.Firebrick;
            this.deleteBtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteBtn.ForeColor = System.Drawing.Color.White;
            this.deleteBtn.Location = new System.Drawing.Point(151, 5);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(89, 46);
            this.deleteBtn.TabIndex = 14;
            this.deleteBtn.Text = "Delete";
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // sortByComboBox
            // 
            this.sortByComboBox.BackColor = System.Drawing.Color.Transparent;
            this.sortByComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.sortByComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sortByComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.sortByComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.sortByComboBox.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold);
            this.sortByComboBox.ForeColor = System.Drawing.Color.Black;
            this.sortByComboBox.ItemHeight = 30;
            this.sortByComboBox.Items.AddRange(new object[] {
            "Alphabetical",
            "Course",
            "Modified Newest",
            "Modified Oldest"});
            this.sortByComboBox.Location = new System.Drawing.Point(759, 35);
            this.sortByComboBox.Name = "sortByComboBox";
            this.sortByComboBox.Size = new System.Drawing.Size(140, 36);
            this.sortByComboBox.TabIndex = 12;
            // 
            // courseDescTableAdapter
            // 
            this.courseDescTableAdapter.ClearBeforeFill = true;
            // 
            // exportAllBtn
            // 
            this.exportAllBtn.BackColor = System.Drawing.Color.Transparent;
            this.exportAllBtn.BorderColor = System.Drawing.Color.DimGray;
            this.exportAllBtn.BorderRadius = 3;
            this.exportAllBtn.BorderThickness = 1;
            this.exportAllBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.exportAllBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.exportAllBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.exportAllBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.exportAllBtn.FillColor = System.Drawing.Color.WhiteSmoke;
            this.exportAllBtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.exportAllBtn.ForeColor = System.Drawing.Color.Black;
            this.exportAllBtn.Location = new System.Drawing.Point(230, 30);
            this.exportAllBtn.Name = "exportAllBtn";
            this.exportAllBtn.Size = new System.Drawing.Size(96, 45);
            this.exportAllBtn.TabIndex = 17;
            this.exportAllBtn.Text = "Export All";
            this.exportAllBtn.Click += new System.EventHandler(this.exportAllBtn_Click);
            // 
            // exportBtn
            // 
            this.exportBtn.BorderColor = System.Drawing.Color.DarkGray;
            this.exportBtn.BorderRadius = 3;
            this.exportBtn.BorderThickness = 1;
            this.exportBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.exportBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.exportBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.exportBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.exportBtn.FillColor = System.Drawing.Color.White;
            this.exportBtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.exportBtn.ForeColor = System.Drawing.Color.Black;
            this.exportBtn.Location = new System.Drawing.Point(132, 30);
            this.exportBtn.Name = "exportBtn";
            this.exportBtn.Size = new System.Drawing.Size(87, 45);
            this.exportBtn.TabIndex = 18;
            this.exportBtn.Text = "Export";
            this.exportBtn.Click += new System.EventHandler(this.exportBtn_Click);
            // 
            // Import
            // 
            this.Import.BorderColor = System.Drawing.Color.DarkGray;
            this.Import.BorderRadius = 3;
            this.Import.BorderThickness = 1;
            this.Import.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Import.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Import.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Import.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Import.FillColor = System.Drawing.Color.White;
            this.Import.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.Import.ForeColor = System.Drawing.Color.Black;
            this.Import.Location = new System.Drawing.Point(31, 30);
            this.Import.Name = "Import";
            this.Import.Size = new System.Drawing.Size(87, 45);
            this.Import.TabIndex = 19;
            this.Import.Text = "Import";
            this.Import.Click += new System.EventHandler(this.Import_Click);
            // 
            // searchBox
            // 
            this.searchBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.searchBox.DefaultText = "";
            this.searchBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.searchBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.searchBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.searchBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.searchBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.searchBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.searchBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.searchBox.Location = new System.Drawing.Point(424, 35);
            this.searchBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.searchBox.Name = "searchBox";
            this.searchBox.PasswordChar = '\0';
            this.searchBox.PlaceholderText = "";
            this.searchBox.SelectedText = "";
            this.searchBox.Size = new System.Drawing.Size(229, 36);
            this.searchBox.TabIndex = 20;
            // 
            // refreshBtn
            // 
            this.refreshBtn.BorderColor = System.Drawing.Color.DarkGray;
            this.refreshBtn.BorderRadius = 3;
            this.refreshBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.refreshBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.refreshBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.refreshBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.refreshBtn.FillColor = System.Drawing.Color.White;
            this.refreshBtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.refreshBtn.ForeColor = System.Drawing.Color.Black;
            this.refreshBtn.Image = global::Course_Description.Properties.Resources.refresh;
            this.refreshBtn.ImageSize = new System.Drawing.Size(30, 30);
            this.refreshBtn.Location = new System.Drawing.Point(911, 30);
            this.refreshBtn.Name = "refreshBtn";
            this.refreshBtn.Size = new System.Drawing.Size(45, 45);
            this.refreshBtn.TabIndex = 21;
            this.refreshBtn.Click += new System.EventHandler(this.refreshBtn_Click);
            // 
            // courseDescBindingSource
            // 
            this.courseDescBindingSource.CurrentChanged += new System.EventHandler(this.courseDescBindingSource_CurrentChanged);
            // 
            // CourseDescription
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1002, 669);
            this.Controls.Add(this.refreshBtn);
            this.Controls.Add(this.searchBox);
            this.Controls.Add(this.Import);
            this.Controls.Add(this.sortByComboBox);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.exportBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.exportAllBtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGV_CD);
            this.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1024, 720);
            this.MinimumSize = new System.Drawing.Size(1024, 720);
            this.Name = "CourseDescription";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CourseDescription";
            this.Load += new System.EventHandler(this.CourseDescription_Load);
            ((System.ComponentModel.ISupportInitialize)(this.courseDescriptionDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGV_CD)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.courseDescBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private CourseDescriptionDataSet courseDescriptionDataSet;
        private System.Windows.Forms.DataGridView dataGV_CD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button closeBtn;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2ComboBox sortByComboBox;
        private System.Windows.Forms.BindingSource courseDescBindingSource;
        private CourseDescriptionDataSetTableAdapters.courseDescTableAdapter courseDescTableAdapter;
        private Guna.UI2.WinForms.Guna2Button deleteBtn;
        private Guna.UI2.WinForms.Guna2Button AddDescBtn;
        private Guna.UI2.WinForms.Guna2Button editDescBtn;
        private Guna.UI2.WinForms.Guna2Button exportAllBtn;
        private Guna.UI2.WinForms.Guna2Button exportBtn;
        private Guna.UI2.WinForms.Guna2Button Import;
        private Guna.UI2.WinForms.Guna2TextBox searchBox;
        private Guna.UI2.WinForms.Guna2Button refreshBtn;
    }
}