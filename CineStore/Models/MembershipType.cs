namespace CineStore.Models;

public class MembershipType
{
    public int Id { get; set; }
    public int SignUpFee { get; set; }
    public int DurationInMonth { get; set; }
    public int DiscountRate { get; set; }
    public string? Name { get; set; }
    public List<Customer>? Customers { get; set; }
}