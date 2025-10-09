using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Azure_Demo.Models;

namespace Azure_Demo.Services;

public class DatabaseService : IDatabaseService
{
    private readonly string _connectionString;
    private readonly ILogger<DatabaseService> _logger;

    public DatabaseService(IConfiguration configuration, ILogger<DatabaseService> logger)
    {
        _connectionString = configuration["SqlConnectionString"] ?? throw new ArgumentNullException("SqlConnectionString not found");
        _logger = logger;
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            _logger.LogInformation("Database connection successful");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database connection failed");
            return false;
        }
    }

    public async Task<List<string>> GetTablesAsync()
    {
        var tables = new List<string>();
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            
            using var command = new SqlCommand("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'", connection);
            using var reader = await command.ExecuteReaderAsync();
            
            while (await reader.ReadAsync())
            {
                tables.Add(reader.GetString(0));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve tables");
        }
        return tables;
    }

    public async Task CreateCalculationTableAsync()
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var createTableSql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Calculations' AND xtype='U')
                CREATE TABLE Calculations (
                    Id int IDENTITY(1,1) PRIMARY KEY,
                    A float NOT NULL,
                    B float NOT NULL,
                    Operation nvarchar(50) NOT NULL,
                    Result float NOT NULL,
                    CreatedAt datetime2 DEFAULT GETDATE()
                )";

            using var command = new SqlCommand(createTableSql, connection);
            await command.ExecuteNonQueryAsync();
            _logger.LogInformation("Calculations table created or already exists");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create calculations table");
            throw;
        }
    }

    public async Task CreateTransactionsTableAsync()
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var createTableSql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Transactions' AND xtype='U')
                CREATE TABLE Transactions (
                    ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
                    DateTime DATETIME,
                    CashType NVARCHAR(50),
                    Card NVARCHAR(50),
                    Money DECIMAL(10, 2),
                    CoffeeName NVARCHAR(100)
                )";

            using var command = new SqlCommand(createTableSql, connection);
            await command.ExecuteNonQueryAsync();
            _logger.LogInformation("Transactions table created or already exists");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create transactions table");
            throw;
        }
    }

    public async Task InsertSampleTransactionDataAsync()
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var insertSql = @"
                INSERT INTO Transactions (DateTime, CashType, Card, Money, CoffeeName) VALUES
                ('2024-03-01 10:15:50.520', 'card', 'ANON-0000-0000-0001', 38.70, 'Latte'),
                ('2024-03-01 12:19:22.539', 'card', 'ANON-0000-0000-0002', 38.70, 'Hot Chocolate'),
                ('2024-03-01 12:20:18.089', 'card', 'ANON-0000-0000-0002', 38.70, 'Hot Chocolate'),
                ('2024-03-01 13:46:33.006', 'card', 'ANON-0000-0000-0003', 28.90, 'Americano'),
                ('2024-03-01 13:48:14.626', 'card', 'ANON-0000-0000-0004', 38.70, 'Latte'),
                ('2024-03-01 15:39:47.726', 'card', 'ANON-0000-0000-0005', 33.80, 'Americano with Milk'),
                ('2024-03-01 16:19:02.756', 'card', 'ANON-0000-0000-0006', 38.70, 'Hot Chocolate'),
                ('2024-03-01 18:39:03.580', 'card', 'ANON-0000-0000-0007', 33.80, 'Americano with Milk'),
                ('2024-03-01 19:22:01.762', 'card', 'ANON-0000-0000-0008', 38.70, 'Cocoa'),
                ('2024-03-01 19:23:15.887', 'card', 'ANON-0000-0000-0008', 33.80, 'Americano with Milk'),
                ('2024-03-01 19:29:17.391', 'card', 'ANON-0000-0000-0009', 33.80, 'Americano with Milk'),
                ('2024-03-02 10:22:06.957', 'card', 'ANON-0000-0000-0010', 28.90, 'Americano'),
                ('2024-03-02 10:41:41.249', 'card', 'ANON-0000-0000-0011', 33.80, 'Americano with Milk'),
                ('2024-03-02 11:59:45.484', 'card', 'ANON-0000-0000-0012', 33.80, 'Americano with Milk'),
                ('2024-03-02 14:38:35.535', 'card', 'ANON-0000-0000-0013', 28.90, 'Americano'),
                ('2024-03-02 16:37:24.475', 'card', 'ANON-0000-0000-0014', 33.80, 'Americano with Milk'),
                ('2024-03-02 17:34:54.969', 'card', 'ANON-0000-0000-0004', 28.90, 'Americano'),
                ('2024-03-03 10:27:18.561', 'card', 'ANON-0000-0000-0015', 38.70, 'Latte'),
                ('2024-03-03 11:33:56.118', 'card', 'ANON-0000-0000-0016', 28.90, 'Cortado'),
                ('2024-03-03 12:26:56.098', 'card', 'ANON-0000-0000-0012', 28.90, 'Americano'),
                ('2024-03-03 13:09:36.321', 'card', 'ANON-0000-0000-0017', 38.70, 'Hot Chocolate'),
                ('2024-03-03 17:06:40.271', 'card', 'ANON-0000-0000-0018', 38.70, 'Cocoa'),
                ('2024-03-03 17:08:45.895', 'card', 'ANON-0000-0000-0019', 28.90, 'Cortado'),
                ('2024-03-03 18:03:23.369', 'card', 'ANON-0000-0000-0020', 33.80, 'Americano with Milk'),
                ('2024-03-03 18:04:27.946', 'card', 'ANON-0000-0000-0020', 33.80, 'Americano with Milk'),
                ('2024-03-03 18:08:04.959', 'card', 'ANON-0000-0000-0020', 38.70, 'Hot Chocolate')";

            using var command = new SqlCommand(insertSql, connection);
            var rowsAffected = await command.ExecuteNonQueryAsync();
            _logger.LogInformation($"Inserted {rowsAffected} sample transaction records");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to insert sample transaction data");
            throw;
        }
    }

    public async Task<List<CoffeeTransaction>> GetTransactionsAsync()
    {
        var transactions = new List<CoffeeTransaction>();
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            
            using var command = new SqlCommand("SELECT TOP 50 ID, DateTime, CashType, Card, Money, CoffeeName FROM Transactions ORDER BY DateTime DESC", connection);
            using var reader = await command.ExecuteReaderAsync();
            
            while (await reader.ReadAsync())
            {
                transactions.Add(new CoffeeTransaction
                {
                    ID = (Guid)reader["ID"],
                    DateTime = (DateTime)reader["DateTime"],
                    CashType = reader["CashType"]?.ToString() ?? string.Empty,
                    Card = reader["Card"]?.ToString() ?? string.Empty,
                    Money = (decimal)reader["Money"],
                    CoffeeName = reader["CoffeeName"]?.ToString() ?? string.Empty
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve transactions");
        }
        return transactions;
    }

    public async Task SaveCalculationAsync(double a, double b, string operation, double result)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var insertSql = "INSERT INTO Calculations (A, B, Operation, Result) VALUES (@A, @B, @Operation, @Result)";
            using var command = new SqlCommand(insertSql, connection);
            
            command.Parameters.AddWithValue("@A", a);
            command.Parameters.AddWithValue("@B", b);
            command.Parameters.AddWithValue("@Operation", operation);
            command.Parameters.AddWithValue("@Result", result);

            await command.ExecuteNonQueryAsync();
            _logger.LogInformation("Calculation saved to database");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save calculation");
            throw;
        }
    }
}