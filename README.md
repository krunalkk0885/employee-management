# Employee Management System (ASP.NET Core MVC + PostgreSQL)


## Tech
- .NET 8, ASP.NET Core MVC
- Entity Framework Core
- **Npgsql (PostgreSQL provider)**

## Database Schema (PostgreSQL)
The table creation script is at: `EmployeeManagement.Web/sql-create-employee-table.sql`

```sql
CREATE TABLE IF NOT EXISTS Employees (
    EmployeeId SERIAL PRIMARY KEY,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    Phone VARCHAR(15),
    Department VARCHAR(100) NOT NULL,
    DateOfJoining DATE NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE
);
```

## Configure Connection String
Edit `EmployeeManagement.Web/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EmployeeDb;Username=postgres;Password=yourpassword"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

> Replace `yourpassword` with your actual Postgres password.

## Install EF Core Provider
From the `EmployeeManagement.Web` folder:

```bash
dotnet restore
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

## Create Database (any one approach)

### A) Using EF Core Migrations (recommended)
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitPostgres
dotnet ef database update
```

### B) Using the SQL script
Connect to your DB and run:
```bash
psql -U postgres -d EmployeeDb -f sql-create-employee-table.sql
```

## Run the App
```bash
cd EmployeeManagement.Web
dotnet run
```
Go to `https://localhost:5001` or `http://localhost:5000` (the console output will show the exact URL).

---

## How to Connect & Check PostgreSQL

### Option 1: Using pgAdmin (GUI)
1. Open **pgAdmin** → Add New Server.
2. **General**: Name = `LocalPostgres` (any name).
3. **Connection**:
   - Host name/address: `localhost`
   - Port: `5432`
   - Maintenance DB: `postgres`
   - Username: `postgres`
   - Password: *your password*
4. Click **Save**.
5. Expand **Servers → LocalPostgres → Databases** and confirm `EmployeeDb` exists.
6. Open **Query Tool** and run:
   ```sql
   \dt
   SELECT * FROM "Employees";
   ```

### Option 2: Using `psql` (CLI)
```bash
# Connect (you will be prompted for the password)
psql -h localhost -U postgres -d EmployeeDb

# List tables
\dt

# Check data
SELECT * FROM "Employees" LIMIT 10;

# Quit
\q
```

> If `EmployeeDb` doesn't exist yet, create it:
```sql
CREATE DATABASE "EmployeeDb";
```

---

## Notes
- If you previously used SQL Server, ensure all old SQL Server packages are removed and the Npgsql package is installed.
- If you hit provider errors, clean the build and restore:
  ```bash
  dotnet clean && dotnet restore
  ```

---

## Project Structure (key parts)
- `Program.cs` → configured with `UseNpgsql(...)`
- `appsettings.json` → PostgreSQL connection string


