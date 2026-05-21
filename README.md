# MySQL Reminder App Example

This project is a super basic example of how to connect a C# WPF application to a MySQL database using the `MySql.Data` NuGet package.

## Features
- Store Reminder Title, Description, and Date.
- Automatic table creation if it doesn't exist.
- Basic CRUD (Create, Read, Delete) functionality.

## Prerequisites
1. **MySQL Server** installed (e.g., via MySQL Installer or XAMPP).
2. **MySQL Workbench** installed.
3. **Visual Studio 2022** (or later).

## Setup Instructions

### 1. Setup MySQL Database
1. Open **MySQL Workbench**.
2. Connect to your local instance.
3. Run the following command in a new query tab:
   ```sql
   CREATE DATABASE task_db;
   ```
   *(The application is configured to create the `Reminders` table automatically.)*

### 2. Configure Connection String
1. Open the project in Visual Studio.
2. Open `DatabaseService.cs`.
3. Locate the `_connectionString` variable:
   ```csharp
   private readonly string _connectionString = "Server=localhost;Uid=root;Pwd=password;Database=task_db;";
   ```
4. Update `Uid` (usually `root`) and `Pwd` to match your MySQL credentials.

### 3. Install Dependencies
If you are starting from scratch or the packages are missing, run this in the Package Manager Console:
```powershell
dotnet add package MySql.Data
```

## How it works
- **Reminder.cs**: A simple model class representing our data structure.
- **DatabaseService.cs**: Contains the MySQL logic.
  - `InitializeDatabase()`: Creates the table if it doesn't exist.
  - `GetAllReminders()`: Retrieves all records using a `SELECT` query.
  - `AddReminder()`: Uses parameterized queries (`@parameter`) to safely insert data and prevent SQL injection.
  - `DeleteReminder()`: Removes a record by its unique ID.
- **MainWindow.xaml/cs**: The user interface that binds buttons and text fields to the service methods.

## Common Issues
- **Connection Error**: Double-check your username and password in `DatabaseService.cs`.
- **Port Error**: If MySQL is not on the default port (3306), add `Port=xxxx;` to your connection string.
