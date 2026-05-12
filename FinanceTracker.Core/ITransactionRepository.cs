using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities;

namespace FinanceTracker.Core
{
    public interface ITransactionRepository
    {
        Task<int> AddAsync(Transaction transaction);
        //Task<IEnumerable<Transaction>> GetAllAsync();

        Task<IEnumerable<Transaction>> GetTransactionsWithCategoriesAsync(); 
    }
}
