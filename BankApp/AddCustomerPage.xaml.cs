using BankDAL;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BankApp
{
    public partial class AddCustomerPage 
    {

        private readonly Entry entryBalanceControl;
        private readonly Entry entryNameControl;
        private readonly ApiService _apiService = new ApiService();
        private Picker datePickerDOBControl;

        public AddCustomerPage()
        {
            InitializeComponent();
        }

        private async void SaveCustomer(object sender, EventArgs e)
        {
            object entryBalance = null;
            var newCustomer = new Customer
            {
                Name = entryNameControl.Text,
                DateOfBirth = datePickerDOBControl.Date,
                Balance = decimal.Parse(entryBalanceControl.Text)
            };

            await _apiService.AddCustomerAsync(newCustomer);
            await Navigation.PopAsync();
        }
    }

}
