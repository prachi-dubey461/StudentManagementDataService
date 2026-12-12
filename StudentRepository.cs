using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentManagementDataService.Data;

public class StudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Set ConnectionStrings:DefaultConnection in appsettings.json.");
    }

    public async Task<List<Student>> GetAllAsync()
    {
        var students = new List<Student>();
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(
            "SELECT StudentId, Name, Course, Age FROM dbo.Students ORDER BY StudentId;", connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            students.Add(new Student(
                reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3)));
        }
        return students;
    }

    // Disconnected model: SqlDataAdapter fills a DataSet; the connection is not held open for later use.
    public async Task<DataTable> GetAllDisconnectedAsync()
    {
        var dataSet = new DataSet();
        await using var connection = new SqlConnection(_connectionString);
        await using var adapter = new SqlDataAdapter(
            "SELECT StudentId, Name, Course, Age FROM dbo.Students ORDER BY StudentId;", connection);
        await Task.Run(() => adapter.Fill(dataSet, "Students"));
        return dataSet.Tables["Students"]!;
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(
            "SELECT StudentId, Name, Course, Age FROM dbo.Students WHERE StudentId = @StudentId;", connection);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = id;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;
        return new Student(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3));
    }

    public async Task<int> CreateAsync(StudentInput input)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(
            @"INSERT INTO dbo.Students (Name, Course, Age)
              OUTPUT INSERTED.StudentId
              VALUES (@Name, @Course, @Age);", connection);
        AddStudentParameters(command, input);
        await connection.OpenAsync();
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task<bool> UpdateAsync(int id, StudentInput input)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(
            @"UPDATE dbo.Students SET Name=@Name, Course=@Course, Age=@Age
              WHERE StudentId=@StudentId;", connection);
        AddStudentParameters(command, input);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = id;
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(
            "DELETE FROM dbo.Students WHERE StudentId=@StudentId;", connection);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = id;
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    // Transaction example: update the student's course and write an audit/enrollment row atomically.
    public async Task<bool> AssignCourseAsync(int studentId, string course)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        try
        {
            await using var update = new SqlCommand(
                "UPDATE dbo.Students SET Course=@Course WHERE StudentId=@StudentId;",
                connection, transaction);
            update.Parameters.Add("@Course", SqlDbType.NVarChar, 100).Value = course;
            update.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
            var rows = await update.ExecuteNonQueryAsync();
            if (rows == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await using var insert = new SqlCommand(
                @"INSERT INTO dbo.CourseHistory (StudentId, Course, ChangedAt)
                  VALUES (@StudentId, @Course, SYSDATETIME());",
                connection, transaction);
            insert.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
            insert.Parameters.Add("@Course", SqlDbType.NVarChar, 100).Value = course;
            await insert.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static void AddStudentParameters(SqlCommand command, StudentInput input)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = input.Name;
        command.Parameters.Add("@Course", SqlDbType.NVarChar, 100).Value = input.Course;
        command.Parameters.Add("@Age", SqlDbType.Int).Value = input.Age;
    }
}
