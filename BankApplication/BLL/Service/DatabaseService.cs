using SQLite;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using BankDAL;

namespace BankApplication
{
    public class DatabaseService : IDatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Customer>().Wait();
        }

        public Task<List<Customer>> GetCustomersAsync()
        {
            return _database.Table<Customer>().ToListAsync();
        }

        public Task<int> AddCustomerAsync(Customer customer)
        {
            return _database.InsertAsync(customer);
        }

        public Task<int> UpdateCustomerAsync(Customer customer)
        {
            return _database.UpdateAsync(customer);
        }

        public Task<int> DeleteCustomerAsync(Customer customer)
        {
            return _database.DeleteAsync(customer);
        }

    }
}
