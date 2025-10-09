using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Azure_Demo.Services;
using Azure_Demo.Models;
using Azure_Demo.Repositories;
using System.Text.Json;

namespace Azure_Demo;

public class DatabaseTrigger
{
    private readonly ILogger<DatabaseTrigger> _logger;
    private readonly IDatabaseService _databaseService;

    public DatabaseTrigger(ILogger<DatabaseTrigger> logger, IDatabaseService databaseService)
    {
        _logger = logger;
        _databaseService = databaseService;
    }

    [Function("TestDatabaseConnection")]
    public async Task<IActionResult> TestConnection([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "database/test")] HttpRequest req)
    {
        _logger.LogInformation("Testing database connection");

        try
        {
            var isConnected = await _databaseService.TestConnectionAsync();
            
            if (isConnected)
            {
                var tables = await _databaseService.GetTablesAsync();
                return new OkObjectResult(new 
                { 
                    Status = "Connected",
                    Message = "Database connection successful",
                    Tables = tables
                });
            }
            else
            {
                return new BadRequestObjectResult(new 
                { 
                    Status = "Failed",
                    Message = "Could not connect to database"
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing database connection");
            return new StatusCodeResult(500);
        }
    }

    [Function("InitializeDatabase")]
    public async Task<IActionResult> InitializeDatabase([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "database/initialize")] HttpRequest req)
    {
        _logger.LogInformation("Initializing database tables");

        try
        {
            await _databaseService.CreateCalculationTableAsync();
            return new OkObjectResult(new 
            { 
                Status = "Success",
                Message = "Database tables initialized successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing database");
            return new BadRequestObjectResult(new 
            { 
                Status = "Failed",
                Message = $"Database initialization failed: {ex.Message}"
            });
        }
    }

    [Function("CreateTransactionsTable")]
    public async Task<IActionResult> CreateTransactionsTable([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "database/transactions/create")] HttpRequest req)
    {
        _logger.LogInformation("Creating Transactions table");

        try
        {
            await _databaseService.CreateTransactionsTableAsync();
            return new OkObjectResult(new 
            { 
                Status = "Success",
                Message = "Transactions table created successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Transactions table");
            return new BadRequestObjectResult(new 
            { 
                Status = "Failed",
                Message = $"Transactions table creation failed: {ex.Message}"
            });
        }
    }

    [Function("InsertSampleTransactionData")]
    public async Task<IActionResult> InsertSampleTransactionData([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "database/transactions/sample")] HttpRequest req)
    {
        _logger.LogInformation("Inserting sample transaction data");

        try
        {
            await _databaseService.InsertSampleTransactionDataAsync();
            return new OkObjectResult(new 
            { 
                Status = "Success",
                Message = "Sample transaction data inserted successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inserting sample transaction data");
            return new BadRequestObjectResult(new 
            { 
                Status = "Failed",
                Message = $"Sample data insertion failed: {ex.Message}"
            });
        }
    }

    [Function("GetTransactions")]
    public async Task<IActionResult> GetTransactions([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "database/transactions")] HttpRequest req)
    {
        _logger.LogInformation("Getting transactions from database");

        try
        {
            var transactions = await _databaseService.GetTransactionsAsync();
            return new OkObjectResult(new 
            { 
                Status = "Success",
                Count = transactions.Count,
                Transactions = transactions
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting transactions");
            return new BadRequestObjectResult(new 
            { 
                Status = "Failed",
                Message = $"Failed to get transactions: {ex.Message}"
            });
        }
    }

    [Function("TestTransactionRepository")]
    public async Task<IActionResult> TestTransactionRepository([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "test/repository")] HttpRequest req)
    {
        _logger.LogInformation("Testing TransactionRepository");

        try
        {
            var repository = new TransactionRepository();
            var connectionTest = repository.TestConnection();
            var transactions = await repository.GetAllTransactionsAsync();
            
            return new OkObjectResult(new 
            { 
                Status = "Success",
                ConnectionTest = connectionTest,
                TransactionCount = transactions.Count,
                Message = "TransactionRepository is working correctly!",
                SampleTransactions = transactions.Take(3)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing TransactionRepository");
            return new BadRequestObjectResult(new 
            { 
                Status = "Failed",
                Message = $"TransactionRepository test failed: {ex.Message}"
            });
        }
    }

    [Function("GetCoffeeNames")]
    public IActionResult GetCoffeeNames([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "coffee/names")] HttpRequest req)
    {
        _logger.LogInformation("Getting all coffee names");

        try
        {
            var coffeeNames = new List<string>
            {
                "Americano",
                "Americano with Milk",
                "Cocoa",
                "Cortado",
                "Hot Chocolate",
                "Latte"
            };

            return new OkObjectResult(new 
            { 
                Status = "Success",
                Count = coffeeNames.Count,
                CoffeeNames = coffeeNames
            }); // 200 OK
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting coffee names");
            return new StatusCodeResult(500); // 500 Internal Server Error
        }
    }

    [Function("InsertTransaction")]
    public async Task<IActionResult> InsertTransaction([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "coffee/transactions")] HttpRequest req)
    {
        _logger.LogInformation("Inserting a new transaction");

        try
        {
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var transaction = System.Text.Json.JsonSerializer.Deserialize<CoffeeTransaction>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (transaction == null)
            {
                return new BadRequestObjectResult(new 
                { 
                    Status = "Failed",
                    Message = "Invalid transaction data"
                }); // 400 Bad Request
            }

            // Set ID and DateTime if not provided
            if (transaction.ID == Guid.Empty)
            {
                transaction.ID = Guid.NewGuid();
            }
            if (transaction.DateTime == default)
            {
                transaction.DateTime = DateTime.Now;
            }

            var repository = new TransactionRepository();
            await repository.InsertTransactionAsync(transaction);

            return new ObjectResult(new 
            { 
                Status = "Success",
                Message = "Transaction inserted successfully",
                TransactionId = transaction.ID,
                Transaction = transaction
            })
            {
                StatusCode = 201 // 201 Created
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inserting transaction");
            return new StatusCodeResult(500); // 500 Internal Server Error
        }
    }

    [Function("GetTransactionCount")]
    public async Task<IActionResult> GetTransactionCount([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "coffee/transactions/count")] HttpRequest req)
    {
        _logger.LogInformation("Getting total number of transactions");

        try
        {
            var repository = new TransactionRepository();
            var count = await repository.GetTransactionCountAsync();

            return new OkObjectResult(new 
            { 
                Status = "Success",
                TotalTransactions = count,
                Message = $"Total number of transactions: {count}"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting transaction count");
            return new StatusCodeResult(500); // 500 Internal Server Error
        }
    }

    [Function("GetCalculations")]
    public async Task<IActionResult> GetCalculations([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "database/calculations")] HttpRequest req)
    {
        _logger.LogInformation("Getting all calculations");

        try
        {
            if (_databaseService is MockDatabaseService mockService)
            {
                var calculations = await mockService.GetCalculationsAsync();
                return new OkObjectResult(new 
                { 
                    Status = "Success",
                    Calculations = calculations,
                    Count = calculations.Count
                });
            }
            else
            {
                return new OkObjectResult(new 
                { 
                    Status = "Success",
                    Message = "Real database - calculation history not implemented yet",
                    Calculations = new List<object>()
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting calculations");
            return new BadRequestObjectResult(new 
            { 
                Status = "Failed",
                Message = $"Failed to get calculations: {ex.Message}"
            });
        }
    }
}