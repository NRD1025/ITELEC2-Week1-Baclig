namespace StudentRecordsSystem
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle = null!;
        private Label lblStudentId = null!;
        private TextBox txtStudentId = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblCourse = null!;
        private ComboBox cmbCourse = null!;
        private Label lblYearLevel = null!;
        private TextBox txtYearLevel = null!;
        private Button btnAdd = null!;
        private Button btnRemove = null!;
        private Button btnUpdate = null!;
        private Button btnClear = null!;
        private Button btnExportCsv = null!;
        private Label lblAttendance = null!;
        private ListBox lstAttendance = null!;
        private Label lblStatusCaption = null!;
        private Label lblStatus = null!;
        private Label lblVersion = null!;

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
            lblTitle = new Label();
            lblStudentId = new Label();
            txtStudentId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblCourse = new Label();
            cmbCourse = new ComboBox();
            lblYearLevel = new Label();
            txtYearLevel = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnExportCsv = new Button();
            lblAttendance = new Label();
            lstAttendance = new ListBox();
            lblStatusCaption = new Label();
            lblStatus = new Label();
            lblVersion = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(712, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "STUDENT ATTENDANCE SYSTEM";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Location = new Point(40, 88);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(65, 15);
            lblStudentId.TabIndex = 1;
            lblStudentId.Text = "Student ID:";
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(40, 108);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.ReadOnly = true;
            txtStudentId.Size = new Size(320, 23);
            txtStudentId.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(400, 88);
            lblName.Name = "lblName";
            lblName.Size = new Size(86, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Student Name:";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(400, 108);
            txtName.Name = "txtName";
            txtName.Size = new Size(320, 23);
            txtName.TabIndex = 1;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(40, 150);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(47, 15);
            lblCourse.TabIndex = 3;
            lblCourse.Text = "Course:";
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Items.AddRange(new object[] { "BSIT", "SOTE", "SOB", "BSP", "SOCJ" });
            cmbCourse.Location = new Point(40, 170);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(320, 23);
            cmbCourse.TabIndex = 2;
            // 
            // lblYearLevel
            // 
            lblYearLevel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblYearLevel.AutoSize = true;
            lblYearLevel.Location = new Point(400, 150);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(62, 15);
            lblYearLevel.TabIndex = 4;
            lblYearLevel.Text = "Year Level:";
            // 
            // txtYearLevel
            // 
            txtYearLevel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtYearLevel.Location = new Point(400, 170);
            txtYearLevel.Name = "txtYearLevel";
            txtYearLevel.Size = new Size(320, 23);
            txtYearLevel.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(40, 218);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(160, 38);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(210, 218);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(160, 38);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "Delete Selected";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += BtnRemove_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(380, 218);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(160, 38);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update Student";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += BtnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.Location = new Point(550, 218);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(170, 38);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            //
            // btnExportCsv
            //
            btnExportCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportCsv.Location = new Point(550, 268);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(170, 30);
            btnExportCsv.TabIndex = 11;
            btnExportCsv.Text = "Export CSV Report";
            btnExportCsv.UseVisualStyleBackColor = true;
            btnExportCsv.Click += BtnExportCsv_Click;
            //
            // lblAttendance
            //
            lblAttendance.AutoSize = true;
            lblAttendance.Location = new Point(40, 278);
            lblAttendance.Name = "lblAttendance";
            lblAttendance.Size = new Size(96, 15);
            lblAttendance.TabIndex = 8;
            lblAttendance.Text = "Student Records:";
            // 
            // lstAttendance
            // 
            lstAttendance.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstAttendance.FormattingEnabled = true;
            lstAttendance.IntegralHeight = false;
            lstAttendance.Location = new Point(40, 302);
            lstAttendance.Name = "lstAttendance";
            lstAttendance.Size = new Size(680, 320);
            lstAttendance.TabIndex = 8;
            lstAttendance.SelectedIndexChanged += LstAttendance_SelectedIndexChanged;
            // 
            // lblStatusCaption
            // 
            lblStatusCaption.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Location = new Point(40, 648);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Size = new Size(42, 15);
            lblStatusCaption.TabIndex = 9;
            lblStatusCaption.Text = "Status:";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoEllipsis = true;
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(40, 672);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(10, 0, 0, 0);
            lblStatus.Size = new Size(680, 36);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Ready.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblVersion
            //
            lblVersion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblVersion.Location = new Point(540, 718);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(180, 20);
            lblVersion.TabIndex = 12;
            lblVersion.TextAlign = ContentAlignment.MiddleRight;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 760);
            Controls.Add(lblTitle);
            Controls.Add(lblStudentId);
            Controls.Add(txtStudentId);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblCourse);
            Controls.Add(cmbCourse);
            Controls.Add(lblYearLevel);
            Controls.Add(txtYearLevel);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Controls.Add(btnUpdate);
            Controls.Add(btnClear);
            Controls.Add(btnExportCsv);
            Controls.Add(lblAttendance);
            Controls.Add(lstAttendance);
            Controls.Add(lblStatusCaption);
            Controls.Add(lblStatus);
            Controls.Add(lblVersion);
            MinimumSize = new Size(700, 760);
            Name = "MainForm";
            Text = "Student Records System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
