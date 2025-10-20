using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Models;

namespace MyApi.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _db;
        public TransactionService(AppDbContext db) => _db = db;

        public async Task<IEnumerable<Transaction>> GetAllAsync()
        {
            return await _db.Transactions
                .Include(t => t.Status)
                .OrderBy(t => t.Id)
                .ToListAsync();
        }

        public async Task<Transaction?> GetByIdAsync(int id)
        {
            return await _db.Transactions
                .Include(t => t.Status)
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}
