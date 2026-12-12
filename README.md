# Student Management Data Service

A beginner-friendly ASP.NET Core Web API project demonstrating ADO.NET CRUD, connected and disconnected data access, SQL transactions, JSON endpoints, and in-memory caching.

## Requirements

- Windows 10/11
- .NET 8 SDK
- SQL Server LocalDB (often installed with Visual Studio) or SQL Server Express
- Visual Studio Code (the blue VS Code application)
- VS Code C# extension (C# Dev Kit or C#)

## 1. Create the database

1. Open SQL Server Management Studio (SSMS).
2. Connect to `(localdb)\\MSSQLLocalDB` (or your SQL Server instance).
3. Open `Database/CreateDatabase.sql`.
4. Execute the script. It creates `StudentDB`, `Students`, and `CourseHistory`.

If you use SQL Server Express instead of LocalDB, edit `ConnectionStrings:DefaultConnection` in `appsettings.json`. Example:
`Server=.\\SQLEXPRESS;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;`

## 2. Open and run in VS Code

1. Extract this ZIP file.
2. In VS Code choose **File > Open Folder** and select the extracted `StudentManagementDataService` folder.
3. Open **Terminal > New Terminal**.
4. Check the SDK: `dotnet --version` (you should have .NET 8).
5. Restore packages: `dotnet restore`
6. Run: `dotnet run`
7. The terminal will show a local address such as `http://localhost:5000` or `https://localhost:7000`. Open the HTTP address in your browser.

If `dotnet` is not recognized, install the .NET 8 SDK from Microsoft's official .NET download page, then restart VS Code.

## 3. API endpoints

| Method | URL | Purpose |
|---|---|---|
| GET | `/api/students` | Get all students (5-minute memory cache) |
| GET | `/api/students/disconnected` | Get all students using SqlDataAdapter + DataSet |
| GET | `/api/students/1` | Get one student |
| POST | `/api/students` | Add a student |
| PUT | `/api/students/1` | Update a student |
| DELETE | `/api/students/1` | Delete a student |
| POST | `/api/students/1/assign-course` | Transaction example: update course + add history row |

Use the local address shown by `dotnet run`, followed by the endpoint path.

### Example POST body

```json
{
  "name": "Meera",
  "course": "BSc IT",
  "age": 20
}
```

### Example PUT body

```json
{
  "name": "Meera Sharma",
  "course": "BSc IT",
  "age": 21
}
```

### Example course assignment body

```json
{
  "course": "MSc IT"
}
```

You can test GET requests in a browser. For POST, PUT, and DELETE, use the VS Code REST Client extension or an API client such as Postman.

## 4. Where the assignment requirements are implemented

- Repository + CRUD + parameterized SQL: `Data/StudentRepository.cs`
- Connected model: `GetAllAsync()` and `GetByIdAsync()` use `SqlConnection`, `SqlCommand`, and `SqlDataReader`.
- Disconnected model: `GetAllDisconnectedAsync()` uses `SqlDataAdapter` and `DataSet`.
- Transaction: `AssignCourseAsync()` commits both changes or rolls them back on failure.
- REST/JSON endpoints: `Program.cs`.
- Memory cache: `GET /api/students`; expiration configured in `appsettings.json`.

## 5. Git and GitHub

After you have successfully run the project locally:

1. Create a GitHub account if you do not already have one.
2. Create a new **empty** repository on GitHub named `StudentManagementDataService`.
3. In the VS Code terminal, from this project folder, run:

```bash
git init
git add .
git commit -m "Initial student data service project"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/StudentManagementDataService.git
git push -u origin main
```

Replace `YOUR-USERNAME` with your GitHub username. Git may ask you to sign in through your browser.

Do not upload passwords or real database credentials. The provided `.gitignore` excludes common build and local files.

## Troubleshooting

- **Cannot connect to LocalDB:** LocalDB may not be installed. Install SQL Server Express LocalDB, or change the connection string to match your installed SQL Server instance.
- **`dotnet` not found:** Install the .NET 8 SDK and restart VS Code.
- **Package restore fails:** Check your internet connection and run `dotnet restore` again.
- **Port differs:** Always use the URL printed in your terminal.
