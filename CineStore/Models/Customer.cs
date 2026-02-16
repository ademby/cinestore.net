namespace CineStore.Models;

public class Customer
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool? isSubscribed { get; set; } 
    public int? MembershipTypeId { get; set; }
    public MembershipType? MembershipType { get; set; } = null!;
    
    public List<Movie>? Movies { get; set; }
}