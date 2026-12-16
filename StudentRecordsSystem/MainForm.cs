using Microsoft.Data.SqlClient;

namespace StudentRecordsSystem
{
    public partial class MainForm : Form
    {
        private readonly StudentRepository _repository = new();
        private readonly string _signedInUsername;

        public MainForm(string signedInUsername)
        {
            _signedInUsername = signedInUsername;
            InitializeComponent();
            Text = $"Student Records System - {_signedInUsername}";
            btnRemove.Enabled = false;
            btnUpdate.Enabled = false;
            Load += MainForm_Load;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadStudents();
                lblStatus.Text = "Student records loaded.";
            }
            catch (Exception ex) when (IsDatabaseError(ex))
            {
                ShowDatabaseError(ex);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadStudentDetails(out string fullName, out string course, out int yearLevel))
            {
                return;
            }

            try
            {
                int studentId = _repository.Add(fullName, course, yearLevel);
                LoadStudents(studentId);
                lblStatus.Text = "Student added successfully.";
            }
            catch (Exception ex) when (IsDatabaseError(ex))
            {
                ShowDatabaseError(ex);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (lstAttendance.SelectedItem is not StudentRecord selectedStudent)
            {
                lblStatus.Text = "Select a student record to update.";
                return;
            }

            if (!TryReadStudentDetails(out string fullName, out string course, out int yearLevel))
            {
                return;
            }

            try
            {
                if (!_repository.Update(selectedStudent.StudentId, fullName, course, yearLevel))
                {
                    lblStatus.Text = "The selected student record no longer exists.";
                    LoadStudents();
                    return;
                }

                LoadStudents(selectedStudent.StudentId);
                lblStatus.Text = "Student updated successfully.";
            }
            catch (Exception ex) when (IsDatabaseError(ex))
            {
                ShowDatabaseError(ex);
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (lstAttendance.SelectedItem is not StudentRecord selectedStudent)
            {
                lblStatus.Text = "Select a student record to delete.";
                return;
            }

            DialogResult result = MessageBox.Show(
                this,
                "Are you sure you want to delete the selected student?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                lblStatus.Text = "Delete cancelled.";
                return;
            }

            try
            {
                if (!_repository.Delete(selectedStudent.StudentId))
                {
                    lblStatus.Text = "The selected student record no longer exists.";
                    LoadStudents();
                    return;
                }

                LoadStudents();
                lblStatus.Text = "Student deleted successfully.";
            }
            catch (Exception ex) when (IsDatabaseError(ex))
            {
                ShowDatabaseError(ex);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            lstAttendance.SelectedIndex = -1;
            txtStudentId.Clear();
            txtName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbCourse.Text = string.Empty;
            txtYearLevel.Clear();
            txtName.Focus();
            lblStatus.Text = "Input fields cleared.";
        }

        private void LstAttendance_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstAttendance.SelectedItem is StudentRecord student)
            {
                txtStudentId.Text = student.StudentId.ToString();
                txtName.Text = student.FullName;
                cmbCourse.Text = student.Course;
                txtYearLevel.Text = student.YearLevel.ToString();
                btnUpdate.Enabled = true;
                btnRemove.Enabled = true;
                return;
            }

            txtStudentId.Clear();
            txtName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbCourse.Text = string.Empty;
            txtYearLevel.Clear();
            btnUpdate.Enabled = false;
            btnRemove.Enabled = false;
        }

        private bool TryReadStudentDetails(out string fullName, out string course, out int yearLevel)
        {
            fullName = txtName.Text.Trim();
            course = cmbCourse.Text.Trim();
            yearLevel = 0;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                lblStatus.Text = "Validation error: Student Name is required.";
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(course))
            {
                lblStatus.Text = "Validation error: Course is required.";
                cmbCourse.Focus();
                return false;
            }

            if (!int.TryParse(txtYearLevel.Text.Trim(), out yearLevel))
            {
                lblStatus.Text = "Validation error: Year Level must be a number from 1 to 4.";
                txtYearLevel.Focus();
                return false;
            }

            if (yearLevel < 1 || yearLevel > 4)
            {
                lblStatus.Text = "Validation error: Year Level must be between 1 and 4.";
                txtYearLevel.Focus();
                return false;
            }

            return true;
        }

        private void LoadStudents(int? selectedStudentId = null)
        {
            List<StudentRecord> students = _repository.GetAll();
            lstAttendance.BeginUpdate();
            lstAttendance.Items.Clear();
            foreach (StudentRecord student in students)
            {
                lstAttendance.Items.Add(student);
            }
            lstAttendance.EndUpdate();

            if (selectedStudentId is int studentId)
            {
                for (int index = 0; index < lstAttendance.Items.Count; index++)
                {
                    if (lstAttendance.Items[index] is StudentRecord student && student.StudentId == studentId)
                    {
                        lstAttendance.SelectedIndex = index;
                        break;
                    }
                }
            }
        }

        private void ShowDatabaseError(Exception exception)
        {
            lblStatus.Text = $"Database error: {exception.Message}";
        }

        private static bool IsDatabaseError(Exception exception) =>
            exception is SqlException or ArgumentException or InvalidOperationException;
    }
}
