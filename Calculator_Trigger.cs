using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Azure_Demo.Models;
using Azure_Demo.Services;

namespace Calculator_Trigger;

public class Calculator_Trigger
{
    private readonly ILogger<Calculator_Trigger> _logger;
    private readonly IDatabaseService _databaseService;

    public Calculator_Trigger(ILogger<Calculator_Trigger> logger, IDatabaseService databaseService)
    {
        _logger = logger;
        _databaseService = databaseService;
    }

    // GET endpoint with URL parameters
    [Function("Calculator_Trigger_Get")]
    public async Task<IActionResult> RunGet([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Calculator_Trigger/{a:double}/{b:double}")] HttpRequest req, double a, double b)
    {
        _logger.LogInformation("C# HTTP GET trigger function processed a request.");
        
        var result = a + b;
        
        // Save to database
        try
        {
            await _databaseService.SaveCalculationAsync(a, b, "add", result);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to save calculation to database");
        }
        
        return new OkObjectResult(new CalculationResult { A = a, B = b, Sum = result });
    }

    // POST endpoint with JSON body
    [Function("Calculator_Trigger_Post")]
    public async Task<IActionResult> RunPost([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "Calculator_Trigger")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP POST trigger function processed a request.");
        
        try
        {
            var request = await req.ReadFromJsonAsync<CalculationRequest>();
            
            if (request == null)
            {
                return new BadRequestObjectResult("Invalid request data");
            }

            double result = request.Operator.ToLower() switch
            {
                "add" => request.A + request.B,
                "subtract" => request.A - request.B,
                "multiply" => request.A * request.B,
                "divide" => request.B != 0 ? request.A / request.B : throw new DivideByZeroException("Cannot divide by zero"),
                _ => throw new ArgumentException($"Unsupported operator: {request.Operator}")
            };

            // Save to database
            try
            {
                await _databaseService.SaveCalculationAsync(request.A, request.B, request.Operator.ToLower(), result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to save calculation to database");
            }

            return new OkObjectResult(new 
            { 
                A = request.A, 
                B = request.B, 
                Operator = request.Operator,
                Result = result 
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing calculation request");
            return new BadRequestObjectResult($"Error: {ex.Message}");
        }
    }
}