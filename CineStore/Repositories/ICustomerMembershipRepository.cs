using CineStore.Models;

namespace CineStore.Repositories;

public interface ICustomerMembershipRepository
{
    Task<IEnumerable<Customer>> GetSubscribedCustomersWithDiscountOver10();
}