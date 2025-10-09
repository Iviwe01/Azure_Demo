using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Azure_Demo.Models;

namespace Azure_Demo.Repositories
{
    public class TransactionRepository
    {
        private readonly string _connectionString;

        public TransactionRepository()
        {
            _connectionString = Environment.GetEnvironmentVariable("SqlConnectionString") ?? 
                              "Server=azurefunctionsdemo.database.windows.net;Database=azurefunctiondb;User Id=Iviwe01;Password=#1Smallz;";
        }

        public async Task<List<CoffeeTransaction>> GetAllTransactionsAsync()
        {
            List<CoffeeTransaction> transactions = new List<CoffeeTransaction>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ID, DateTime, CashType, Card, Money, CoffeeName FROM Transactions";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CoffeeTransaction transaction = new CoffeeTransaction
                                {
                                    ID = reader.GetGuid("ID"),
                                    DateTime = reader.GetDateTime("DateTime"),
                                    CashType = reader.GetString("CashType"),
                                    Card = reader.GetString("Card"),
                                    Money = reader.GetDecimal("Money"),
                                    CoffeeName = reader.GetString("CoffeeName")
                                };
                                transactions.Add(transaction);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception if needed
                        System.Diagnostics.Debug.WriteLine($"Database error: {ex.Message}");
                        throw; // Re-throw the exception to be handled by the Azure Function runtime
                    }
                }
            }
            return transactions;
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetTransactionCountAsync()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Transactions";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        await connection.OpenAsync();
                        var result = await command.ExecuteScalarAsync();
                        return Convert.ToInt32(result);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Database error: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public async Task InsertTransactionAsync(CoffeeTransaction transaction)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Transactions (ID, DateTime, CashType, Card, Money, CoffeeName) 
                               VALUES (@ID, @DateTime, @CashType, @Card, @Money, @CoffeeName)";
                
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", transaction.ID);
                    command.Parameters.AddWithValue("@DateTime", transaction.DateTime);
                    command.Parameters.AddWithValue("@CashType", transaction.CashType ?? string.Empty);
                    command.Parameters.AddWithValue("@Card", transaction.Card ?? string.Empty);
                    command.Parameters.AddWithValue("@Money", transaction.Money);
                    command.Parameters.AddWithValue("@CoffeeName", transaction.CoffeeName ?? string.Empty);

                    try
                    {
                        await connection.OpenAsync();
                        await command.ExecuteNonQueryAsync();
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Database error: {ex.Message}");
                        throw;
                    }
                }
            }
        }
    }
}