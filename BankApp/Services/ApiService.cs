using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using BankApp.Models;
using BankDAL;

namespace BankApp
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _client;

        public ApiService()
        {
            _client = new HttpClient { BaseAddress = new Uri("https://localhost:5001/api/Customer") };
        }
        public async Task<List<Customer>> GetCustomersAsync()
        {
            var response = await _client.GetStringAsync("customers");
            return JsonSerializer.Deserialize<List<Customer>>(response);
        }

        public async Task<Customer> GetCustomerByIdAsync(int id)
        {
            var response = await _client.GetStringAsync($"customers/{id}");
            return JsonSerializer.Deserialize<Customer>(response);
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            var json = JsonSerializer.Serialize(customer);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _client.PostAsync("customers", content);
        }

        public async Task UpdateCustomerAsync(int id, Customer customer)
        {
            var json = JsonSerializer.Serialize(customer);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _client.PutAsync($"customers/{id}", content);
        }

        public async Task DeleteCustomerAsync(int id)
        {
            await _client.DeleteAsync($"customers/{id}");
        }
    }
}
