using Android.Net;
using BankDAL;

namespace BankApp
{
    public partial class MainPage : ContentPage
    {
        private readonly ApiService _apiService = new ApiService();
        private List<Customer> customers = new List<Customer>();

        public List<Customer> customerList { get; set; }
        public MainPage()
        {
            InitializeComponent();
            LoadCustomers();

        }

        private async void LoadCustomers()
        {
            customers = await _apiService.GetCustomersAsync();
            customerList.ItemsSource = customers;
            lblNoRecords.IsVisible = customers.Count == 0;
        }

        private async void AddCustomer(object sender, EventArgs e)
        {
            var newCustomer = new Customer { Name = "John Doe", DateOfBirth = DateTime.Now, Balance = 100.00m };
            await _apiService.AddCustomerAsync(newCustomer);
            LoadCustomers();
        }
    }

}
