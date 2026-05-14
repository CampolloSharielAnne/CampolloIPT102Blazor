using Microsoft.Data.SqlClient;
using System;
using System.Threading.Tasks;

namespace CampolloWPF.Services;

public class DatabaseInitializer
{
    private readonly string _connectionString;

    public DatabaseInitializer(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task InitializeAsync()
    {
        try
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            var databaseName = builder.InitialCatalog;
            builder.InitialCatalog = "master";
            var masterConnectionString = builder.ConnectionString;

            using (var connection = new SqlConnection(masterConnectionString))
            {
                await connection.OpenAsync();

                var checkDbCommand = connection.CreateCommand();
                checkDbCommand.CommandText = $"SELECT database_id FROM sys.databases WHERE Name = '{databaseName}'";
                var dbExists = await checkDbCommand.ExecuteScalarAsync();

                if (dbExists == null)
                {
                    var createDbCommand = connection.CreateCommand();
                    createDbCommand.CommandText = $"CREATE DATABASE [{databaseName}]";
                    await createDbCommand.ExecuteNonQueryAsync();
                }
            }

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var createTableCommand = connection.CreateCommand();
                createTableCommand.CommandText = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Brand')
                    BEGIN
                        CREATE TABLE Brand (
                            BrandId INT IDENTITY(1,1) PRIMARY KEY,
                            BrandName NVARCHAR(100) NOT NULL,
                            Category NVARCHAR(100) NOT NULL,
                            Country NVARCHAR(100) NOT NULL,
                            YearEstablished INT NOT NULL
                        )
                    END";
                await createTableCommand.ExecuteNonQueryAsync();

                await CreateStoredProceduresAsync(connection);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Database initialization failed: {ex.Message}", ex);
        }
    }

    private async Task CreateStoredProceduresAsync(SqlConnection connection)
    {
        var procedures = new[]
        {
            @"IF NOT EXISTS (SELECT * FROM sys.procedures WHERE name = 'CreateBrand')
              BEGIN
                  EXEC('CREATE PROCEDURE CreateBrand
                      @BrandName NVARCHAR(100),
                      @Category NVARCHAR(100),
                      @Country NVARCHAR(100),
                      @YearEstablished INT
                  AS
                  BEGIN
                      INSERT INTO Brand (BrandName, Category, Country, YearEstablished)
                      VALUES (@BrandName, @Category, @Country, @YearEstablished)
                  END')
              END",

            @"IF NOT EXISTS (SELECT * FROM sys.procedures WHERE name = 'UpdateBrand')
              BEGIN
                  EXEC('CREATE PROCEDURE UpdateBrand
                      @BrandId INT,
                      @BrandName NVARCHAR(100),
                      @Category NVARCHAR(100),
                      @Country NVARCHAR(100),
                      @YearEstablished INT
                  AS
                  BEGIN
                      UPDATE Brand
                      SET BrandName = @BrandName,
                          Category = @Category,
                          Country = @Country,
                          YearEstablished = @YearEstablished
                      WHERE BrandId = @BrandId
                  END')
              END",

            @"IF NOT EXISTS (SELECT * FROM sys.procedures WHERE name = 'DeleteBrand')
              BEGIN
                  EXEC('CREATE PROCEDURE DeleteBrand
                      @BrandId INT
                  AS
                  BEGIN
                      DELETE FROM Brand WHERE BrandId = @BrandId
                  END')
              END",

            @"IF NOT EXISTS (SELECT * FROM sys.procedures WHERE name = 'GetAllBrands')
              BEGIN
                  EXEC('CREATE PROCEDURE GetAllBrands
                  AS
                  BEGIN
                      SELECT BrandId, BrandName, Category, Country, YearEstablished
                      FROM Brand
                      ORDER BY BrandName
                  END')
              END",

            @"IF NOT EXISTS (SELECT * FROM sys.procedures WHERE name = 'ReadBrandById')
              BEGIN
                  EXEC('CREATE PROCEDURE ReadBrandById
                      @BrandId INT
                  AS
                  BEGIN
                      SELECT BrandId, BrandName, Category, Country, YearEstablished
                      FROM Brand
                      WHERE BrandId = @BrandId
                  END')
              END"
        };

        foreach (var procedure in procedures)
        {
            var command = connection.CreateCommand();
            command.CommandText = procedure;
            await command.ExecuteNonQueryAsync();
        }
    }
}
