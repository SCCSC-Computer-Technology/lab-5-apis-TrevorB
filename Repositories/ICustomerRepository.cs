using Cpt206SqlServer;
namespace NorthwindWebApi.Repositories
{
    public interface ICustomerRepository
    {
        //crud operations for out interface
        Task<IEnumerable<Customer>> RetrieveAllAsync();
        Task<Customer?> RetrieveAsync(string id);
        Task<Customer?> UpdateAsync(string id,Customer c);
        Task<bool?> DeleteAsync(string id);
        Task<Customer?> CreateAsync(Customer c);

    }
}
