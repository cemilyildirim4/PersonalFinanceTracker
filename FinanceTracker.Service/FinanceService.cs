using System;
using System.Collections.Generic;
using FinanceTracker.Core;
using FinanceTracker.Core.Entities.Enums;

namespace FinanceTracker.Service
{
    public class FinanceService 
    {
        private readonly ITransactionRepository _repo;

        public FinanceService(ITransactionRepository repo)
        {
            _repo = repo;
        }

        public async Task<decimal> GetTotalBalanceAsync()
        {
            var transactions = await _repo.GetTransactionsWithCategoriesAsync();

            decimal balance = 0;
            foreach (var t in transactions)
            {
                if (t.Category.Type == TransactionType.Income)
                    balance += t.Amount;
                else 
                    balance -= t.Amount;
            }
            return balance;
        }

        public async Task<Dictionary<string,decimal>> GetExpenseByCategoryAsync()
        {
            var transactions = await _repo.GetTransactionsWithCategoriesAsync();

            return transactions
                .Where(t => t.Category.Type == TransactionType.Expense)
                .GroupBy(t => t.Category.Name)
                .ToDictionary(g => g.Key , g => g.Sum(t => t.Amount));
        }
    }
}
