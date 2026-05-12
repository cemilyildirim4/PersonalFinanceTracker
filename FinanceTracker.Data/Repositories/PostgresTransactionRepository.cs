using Dapper;
using FinanceTracker.Core;
using FinanceTracker.Core.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FinanceTracker.Data.Repositories
{
    public class PostgresTransactionRepository : ITransactionRepository
    {
        private readonly string _connectionString;

        public PostgresTransactionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection GetConnection()
        {
            return new Npgsql.NpgsqlConnection(_connectionString);
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsWithCategoriesAsync()
        {
            const string query = @"
                select t.* , c.*
                from transactions t
                inner join categories c on t.category_id = c.id
            ";
            using var connection = GetConnection();

            var result = await connection.QueryAsync<Transaction , Category , Transaction>(
                query,
                (transaction , category )=>
                {
                    transaction.Category = category;
                    return transaction;
                },
                splitOn: "id"
                );
            return result;
        }
        public async Task<int> AddAsync(Transaction transaction)
        {
            const string query = @"
                    insert into transactions (category_id , amount , description , transaction_date)
                    values (@CategoryId , @Amount , @Description , @TransactionDate)";
            using var connection = GetConnection();
            return await connection.ExecuteAsync(query, transaction);
        }
    }
}
