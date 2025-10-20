using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MyApi.Models;

namespace MyApi.Data
{
    public static class Seeder
    {
        public static async Task SeedAsync(AppDbContext db, string jsonFilePath)
        {
            if (await db.Statuses.AnyAsync() || !File.Exists(jsonFilePath))
                return;

            var json = await File.ReadAllTextAsync(jsonFilePath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // status array (jika ada)
            if (root.TryGetProperty("status", out var statusArray))
            {
                foreach (var s in statusArray.EnumerateArray())
                {
                    int id = s.GetProperty("id").GetInt32();
                    if (!await db.Statuses.AnyAsync(x => x.Id == id))
                    {
                        var st = new Status
                        {
                            Id = id,
                            Name = s.GetProperty("name").GetString() ?? ""
                        };
                        db.Statuses.Add(st);
                    }
                }
            }
            // data transactions
            if (root.TryGetProperty("data", out var transactions))
            {
                foreach (var t in transactions.EnumerateArray())
                {
                    int id = t.GetProperty("id").GetInt32();
                    if (!await db.Transactions.AnyAsync(x => x.Id == id))
                    {
                        var amountStr = t.GetProperty("amount").GetString() ?? "0";
                        decimal.TryParse(amountStr, out decimal amount);

                        DateTime.TryParse(t.GetProperty("transactionDate").GetString(), out DateTime txDate);
                        DateTime.TryParse(t.GetProperty("createOn").GetString(), out DateTime createOn);

                        var tran = new Transaction
                        {
                            Id = id,
                            ProductID = t.GetProperty("productID").GetString(),
                            ProductName = t.GetProperty("productName").GetString(),
                            Amount = amount,
                            CustomerName = t.GetProperty("customerName").GetString(),
                            StatusId = t.GetProperty("status").GetInt32(),
                            TransactionDate = txDate,
                            CreateBy = t.GetProperty("createBy").GetString(),
                            CreateOn = createOn
                        };
                        db.Transactions.Add(tran);
                    }
                }
            }
        }
    }
}
    
