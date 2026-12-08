namespace Week3_Prototype
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Button btnAdd = null!;
        private Button btnRemove = null!;
        private Label lblAttendance = null!;
        private ListBox lstAttendance = null!;
        private Label lblStatusCaption = null!;
        private Label lblStatus = null!;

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
            lblName = new Label();
            txtName = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            lblAttendance = new Label();
            lstAttendance = new ListBox();
            lblStatusCaption = new Label();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(24, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(712, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "STUDENT ATTENDANCE SYSTEM";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(40, 96);
            lblName.Name = "lblName";
            lblName.Size = new Size(82, 15);
            lblName.TabIndex = 1;
            lblName.Text = "Student Name:";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(40, 120);
            txtName.Name = "txtName";
            txtName.Size = new Size(680, 23);
            txtName.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnAdd.Location = new Point(40, 168);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(320, 42);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemove.Location = new Point(400, 168);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(320, 42);
            btnRemove.TabIndex = 2;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += BtnRemove_Click;
            // 
            // lblAttendance
            // 
            lblAttendance.AutoSize = true;
            lblAttendance.Location = new Point(40, 236);
            lblAttendance.Name = "lblAttendance";
            lblAttendance.Size = new Size(91, 15);
            lblAttendance.TabIndex = 2;
            lblAttendance.Text = "Attendance List:";
            // 
            // lstAttendance
            // 
            lstAttendance.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstAttendance.FormattingEnabled = true;
            lstAttendance.IntegralHeight = false;
            lstAttendance.ItemHeight = 15;
            lstAttendance.Location = new Point(40, 260);
            lstAttendance.Name = "lstAttendance";
            lstAttendance.Size = new Size(680, 362);
            lstAttendance.TabIndex = 3;
            // 
            // lblStatusCaption
            // 
            lblStatusCaption.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Location = new Point(40, 648);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Size = new Size(42, 15);
            lblStatusCaption.TabIndex = 3;
            lblStatusCaption.Text = "Status:";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(40, 672);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(10, 0, 0, 0);
            lblStatus.Size = new Size(680, 36);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Ready.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 760);
            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Controls.Add(lblAttendance);
            Controls.Add(lstAttendance);
            Controls.Add(lblStatusCaption);
            Controls.Add(lblStatus);
            MinimumSize = new Size(680, 640);
            Name = "Form1";
            Text = "Student Attendance System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
