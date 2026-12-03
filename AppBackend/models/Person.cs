namespace AppBackend.Models;

public class Person : BaseEntity
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public Gender Gender { get; set; }
    public int Phone { get; set; }
    public Customer? Customer { get; set; }
    public User? User { get; set; }
}
