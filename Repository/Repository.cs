using Dapper;
using Microsoft.Data.SqlClient;
using Repository.Interfaces;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Repository;

public class Repository : IRepository
{
    private readonly string _connectionString;

    public Repository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task SaveDataAsync(string storedProcedure, DynamicParameters parameters)
    {
        using IDbConnection connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<T>> GetDataAsync<T>(string storedProcedure, DynamicParameters parameters)
    {
        using IDbConnection connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
    }
}
