namespace BankDAL
{
    public interface IUnitOfWork
    {
        IGenericRepository<Customer> CustomerRepository { get; }
        Task<int> SaveAsync();
   
    }
}
