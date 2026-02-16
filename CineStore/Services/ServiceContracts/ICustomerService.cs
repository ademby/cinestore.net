using CineStore.Models;

namespace CineStore.Services.ServiceContracts;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetSubscribedCustomersWithDiscountOver10();
}