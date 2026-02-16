using CineStore.Models;
using CineStore.Repositories;
using CineStore.Services.ServiceContracts;

namespace CineStore.Services.Services;

public class CustomerService(ICustomerMembershipRepository customerMembershipRepo)
    : ICustomerService
{
    public async Task<IEnumerable<Customer>> GetSubscribedCustomersWithDiscountOver10()
    {
        return await customerMembershipRepo.GetSubscribedCustomersWithDiscountOver10();
    }
}