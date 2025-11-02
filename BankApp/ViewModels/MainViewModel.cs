using System.Collections.ObjectModel;
using System.Windows.Input;
using BankApp;
using BankDAL;

public class MainViewModel
{
    private readonly IApiService _apiService;
    public ObservableCollection<Customer> Customers { get; set; } = new();

    public ICommand LoadCustomersCommand { get; }

    public MainViewModel(IApiService apiService)
    {
        _apiService = apiService;
        LoadCustomersCommand = new Command(async () => await LoadCustomers());
    }

    private async Task LoadCustomers()
    {
        var customers = await _apiService.GetCustomersAsync();
        Customers.Clear();
        foreach (var customer in customers)
        {
            Customers.Add(customer);
        }
    }
}
