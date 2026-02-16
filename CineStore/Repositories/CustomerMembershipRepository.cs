using CineStore.Data;
using CineStore.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStore.Repositories;

public class CustomerMembershipRepository(ApplicationDbContext context) : ICustomerMembershipRepository
{
    private readonly DbSet<MembershipType> _memberships = context.Set<MembershipType>();
    private readonly DbSet<Customer> _customers = context.Set<Customer>();
    public async Task<IEnumerable<Customer>> GetSubscribedCustomersWithDiscountOver10()
    {
        return await (
            from customer in _customers 
            join membership in _memberships
            on customer.MembershipTypeId  equals membership.Id
            where customer.isSubscribed == true && membership.DiscountRate >= 10
            select customer
            ).ToListAsync();
    }
}