# Campollo Brand Management System

Clean Architecture WPF application with automatic database initialization using Dapper ORM and SQL Server LocalDB.

## Architecture

- **Domain Layer**: Models, Commands, and Queries interfaces
- **Repository Layer**: Base repository with Dapper implementation
- **Framework Layer**: Command and Query implementations
- **WPF App Layer**: MVVM pattern with Views, ViewModels, Commands, and Services

## Features

- ✅ Clean Architecture (4 layers)
- ✅ MVVM Pattern
- ✅ Dapper ORM (NO Entity Framework)
- ✅ SQL Server LocalDB with Stored Procedures
- ✅ Dependency Injection
- ✅ Automatic Database Initialization
- ✅ Modern gradient UI design
- ✅ Full CRUD operations
- ✅ Search/Filter functionality
- ✅ Edit mode (Add/Update)

## Database

- **Server**: (localdb)\MSSQLLocalDB
- **Database**: CampolloIPT102
- **Table**: Brand (BrandId, BrandName, Category, Country, YearEstablished)
- **Stored Procedures**: CreateBrand, UpdateBrand, DeleteBrand, GetAllBrands, ReadBrandById

## Setup

1. Open `CampolloIPT102.sln` in Visual Studio
2. Build the solution
3. Run the application - database will be created automatically on first run

## Manual Database Setup (Optional)

If you prefer manual setup:

```powershell
.\Setup-Database.ps1
```

Or use SQL Server Management Studio with `DatabaseSetup.sql`

## Project Structure

```
CampolloIPT102/
├── Domain/
│   ├── Models/
│   ├── Commands/
│   └── Queries/
├── Repository/
│   ├── Interfaces/
│   └── Repository.cs
├── Framework/
│   ├── Commands/
│   ├── Queries/
│   └── Extensions/
├── CampolloWPF/
│   ├── Commands/
│   ├── ViewModels/
│   ├── Views/
│   ├── Services/
│   ├── Stores/
│   └── App.xaml.cs
└── BrandData/
    ├── Table/
    └── StoredProcedure/
```

## Technologies

- .NET 10.0
- WPF
- Dapper
- Microsoft.Data.SqlClient
- Microsoft.Extensions.DependencyInjection
- SQL Server LocalDB
