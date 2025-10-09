using Microsoft.Extensions.Logging;
using Azure_Demo.Models;

namespace Azure_Demo.Services;

public class MockDatabaseService : IDatabaseService
{
    private readonly ILogger<MockDatabaseService> _logger;
    private readonly List<CalculationRecord> _calculations;

    public MockDatabaseService(ILogger<MockDatabaseService> logger)
    {
        _logger = logger;
        _calculations = new List<CalculationRecord>();
    }

    public async Task<bool> TestConnectionAsync()
    {
        _logger.LogInformation("Mock database connection test - always successful");
        await Task.Delay(100); // Simulate network delay
        return true;
    }

    public async Task<List<string>> GetTablesAsync()
    {
        _logger.LogInformation("Getting mock database tables");
        await Task.Delay(100);
        return new List<string> { "Calculations", "MockTable1", "MockTable2" };
    }

    public async Task CreateCalculationTableAsync()
    {
        _logger.LogInformation("Mock: Calculations table created successfully");
        await Task.Delay(100);
    }

    public async Task CreateTransactionsTableAsync()
    {
        _logger.LogInformation("Mock: Transactions table created successfully");
        await Task.Delay(100);
    }

    public async Task InsertSampleTransactionDataAsync()
    {
        _logger.LogInformation("Mock: Sample transaction data inserted successfully");
        await Task.Delay(200);
    }

    public async Task<List<CoffeeTransaction>> GetTransactionsAsync()
    {
        _logger.LogInformation("Mock: Getting transactions from mock database");
        await Task.Delay(100);
        return new List<CoffeeTransaction>
        {
            new CoffeeTransaction { ID = Guid.NewGuid(), DateTime = DateTime.Now.AddDays(-1), CashType = "card", Card = "MOCK-CARD", Money = 35.50m, CoffeeName = "Mock Latte" },
            new CoffeeTransaction { ID = Guid.NewGuid(), DateTime = DateTime.Now.AddHours(-2), CashType = "card", Card = "MOCK-CARD", Money = 28.90m, CoffeeName = "Mock Americano" }
        };
    }

    public async Task SaveCalculationAsync(double a, double b, string operation, double result)
    {
        _logger.LogInformation("Saving calculation to mock database");
        var record = new CalculationRecord
        {
            Id = _calculations.Count + 1,
            A = a,
            B = b,
            Operation = operation,
            Result = result,
            CreatedAt = DateTime.UtcNow
        };
        
        _calculations.Add(record);
        _logger.LogInformation($"Saved calculation: {a} {operation} {b} = {result}");
        await Task.Delay(50);
    }

    public async Task<List<CalculationRecord>> GetCalculationsAsync()
    {
        _logger.LogInformation("Getting all calculations from mock database");
        await Task.Delay(100);
        return _calculations.ToList();
    }
}

public class CalculationRecord
{
    public int Id { get; set; }
    public double A { get; set; }
    public double B { get; set; }
    public string Operation { get; set; } = string.Empty;
    public double Result { get; set; }
    public DateTime CreatedAt { get; set; }
}

public interface IDatabaseService
{
    Task<bool> TestConnectionAsync();
    Task<List<string>> GetTablesAsync();
    Task CreateCalculationTableAsync();
    Task CreateTransactionsTableAsync();
    Task InsertSampleTransactionDataAsync();
    Task<List<CoffeeTransaction>> GetTransactionsAsync();
    Task SaveCalculationAsync(double a, double b, string operation, double result);
}