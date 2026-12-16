using Microsoft.Data.SqlClient;
using System.Text;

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
            lblVersion.Text = $"Version: {Application.ProductVersion}";
            btnRemove.Enabled = false;
            btnUpdate.Enabled = false;
            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            LoadLastCourse();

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

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            SaveLastCourse();
        }

        private void LoadLastCourse()
        {
            try
            {
                string settingsPath = Path.Combine(GetAppDataDirectory(), "settings.txt");
                if (!File.Exists(settingsPath))
                {
                    return;
                }

                string savedCourse = File.ReadAllText(settingsPath).Trim();
                if (cmbCourse.Items.Contains(savedCourse))
                {
                    cmbCourse.SelectedItem = savedCourse;
                }
                else if (!string.IsNullOrEmpty(savedCourse))
                {
                    cmbCourse.Text = savedCourse;
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(this, "The saved course setting could not be read because access was denied.", "Settings unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                MessageBox.Show(this, "The saved course setting could not be read. You can continue without it.", "Settings unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SaveLastCourse()
        {
            try
            {
                string settingsPath = Path.Combine(GetAppDataDirectory(), "settings.txt");
                File.WriteAllText(settingsPath, cmbCourse.Text.Trim());
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(this, "The course setting could not be saved because access was denied.", "Settings not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppendLogFailure("course setting save");
            }
            catch (IOException)
            {
                MessageBox.Show(this, "The course setting could not be saved. Check available disk space and try again.", "Settings not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppendLogFailure("course setting save");
            }
        }

        private static string GetAppDataDirectory()
        {
            string directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "StudentRecordsSystem");
            Directory.CreateDirectory(directory);
            return directory;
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
                AppendLogFailure("student add");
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
                AppendLogFailure("student update");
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
                AppendLogFailure("student delete");
            }
        }

        private void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                AddExtension = true,
                DefaultExt = "csv",
                FileName = "student-records.csv",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Export student records"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                List<StudentRecord> students = _repository.GetAll();
                var rows = new List<string> { "StudentId,FullName,Course,YearLevel" };
                rows.AddRange(students.Select(student =>
                    $"{student.StudentId},{EscapeCsv(student.FullName)},{EscapeCsv(student.Course)},{student.YearLevel}"));
                File.WriteAllLines(dialog.FileName, rows, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                lblStatus.Text = "Student report exported successfully.";
            }
            catch (UnauthorizedAccessException)
            {
                lblStatus.Text = "The report could not be saved because access was denied.";
                AppendLogFailure("CSV report save");
            }
            catch (IOException)
            {
                lblStatus.Text = "The report could not be saved. Check the file path and available disk space.";
                AppendLogFailure("CSV report save");
            }
            catch (Exception ex) when (IsDatabaseError(ex))
            {
                ShowDatabaseError(ex);
            }
        }

        private static string EscapeCsv(string value) =>
            $"\"{value.Replace("\"", "\"\"")}\"";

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

        private void AppendLogFailure(string operation)
        {
            string message = $"Failed {operation} for username={_signedInUsername}";
            if (!AppLogger.TryWrite("ERROR", message, out string error))
            {
                lblStatus.Text += $" | Could not write application log: {error}";
            }
        }

        private static bool IsDatabaseError(Exception exception) =>
            exception is SqlException or ArgumentException or InvalidOperationException;
    }
}
