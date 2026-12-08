namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnRemove.Enabled = lstAttendance.Items.Count > 0;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string studentName = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(studentName))
            {
                MessageBox.Show(
                    this,
                    "Please enter a student name.",
                    "Student name required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            lstAttendance.Items.Add(studentName);
            lstAttendance.SelectedIndex = lstAttendance.Items.Count - 1;
            btnRemove.Enabled = true;
            txtName.Clear();
            txtName.Focus();
            lblStatus.Text = "Student added successfully.";
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (lstAttendance.SelectedIndex < 0)
            {
                MessageBox.Show(
                    this,
                    "Please select a student to remove.",
                    "No student selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                lblStatus.Text = "No student selected.";
                return;
            }

            DialogResult result = MessageBox.Show(
                this,
                "Are you sure you want to remove the selected student?",
                "Confirm removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                lstAttendance.Items.RemoveAt(lstAttendance.SelectedIndex);
                btnRemove.Enabled = lstAttendance.Items.Count > 0;
                lblStatus.Text = "Student removed successfully.";
            }
            else
            {
                lblStatus.Text = "Remove cancelled.";
            }
        }
    }
}
