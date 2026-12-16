using Microsoft.Data.SqlClient;

namespace StudentRecordsSystem;

internal sealed class StudentRepository
{
    private const string DefaultConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=StudentAttendanceDb;Integrated Security=true;TrustServerCertificate=true;";

    private readonly string _connectionString =
        Environment.GetEnvironmentVariable("STUDENT_ATTENDANCE_CONNECTION_STRING") ?? DefaultConnectionString;

    public List<StudentRecord> GetAll()
    {
        var students = new List<StudentRecord>();
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "SELECT StudentId, FullName, Course, YearLevel FROM dbo.Students ORDER BY StudentId;",
            connection);

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            students.Add(new StudentRecord(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3)));
        }

        return students;
    }

    public int Add(string fullName, string course, int yearLevel)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "INSERT INTO dbo.Students (FullName, Course, YearLevel) " +
            "OUTPUT INSERTED.StudentId VALUES (@FullName, @Course, @YearLevel);",
            connection);
        AddStudentParameters(command, fullName, course, yearLevel);

        connection.Open();
        return (int)command.ExecuteScalar()!;
    }

    public bool Update(int studentId, string fullName, string course, int yearLevel)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "UPDATE dbo.Students SET FullName = @FullName, Course = @Course, YearLevel = @YearLevel " +
            "WHERE StudentId = @StudentId;",
            connection);
        AddStudentParameters(command, fullName, course, yearLevel);
        command.Parameters.AddWithValue("@StudentId", studentId);

        connection.Open();
        return command.ExecuteNonQuery() == 1;
    }

    public bool Delete(int studentId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "DELETE FROM dbo.Students WHERE StudentId = @StudentId;",
            connection);
        command.Parameters.AddWithValue("@StudentId", studentId);

        connection.Open();
        return command.ExecuteNonQuery() == 1;
    }

    public void AddUser(string username, string password)
    {
        byte[] salt = PasswordHasher.CreateSalt();
        byte[] hash = PasswordHasher.HashPassword(password, salt);

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "INSERT INTO dbo.Users (Username, Salt, Hash) VALUES (@Username, @Salt, @Hash);",
            connection);
        command.Parameters.Add("@Username", System.Data.SqlDbType.NVarChar, 100).Value = username;
        command.Parameters.Add("@Salt", System.Data.SqlDbType.VarBinary, 16).Value = salt;
        command.Parameters.Add("@Hash", System.Data.SqlDbType.VarBinary, 32).Value = hash;

        connection.Open();
        command.ExecuteNonQuery();
    }

    public UserCredentials? GetUserCredentials(string username)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "SELECT Salt, Hash FROM dbo.Users WHERE Username = @Username;",
            connection);
        command.Parameters.Add("@Username", System.Data.SqlDbType.NVarChar, 100).Value = username;

        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read()
            ? new UserCredentials((byte[])reader["Salt"], (byte[])reader["Hash"])
            : null;
    }

    private static void AddStudentParameters(SqlCommand command, string fullName, string course, int yearLevel)
    {
        command.Parameters.AddWithValue("@FullName", fullName);
        command.Parameters.AddWithValue("@Course", course);
        command.Parameters.AddWithValue("@YearLevel", yearLevel);
    }
}

internal sealed record UserCredentials(byte[] Salt, byte[] Hash);

internal sealed record StudentRecord(int StudentId, string FullName, string Course, int YearLevel)
{
    public override string ToString() =>
        $"{StudentId}  |  {FullName}  |  {Course}  |  Year {YearLevel}";
}
