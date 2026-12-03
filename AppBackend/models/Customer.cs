namespace AppBackend.Models;

public class Customer : BaseEntity
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public string? LastName { get; set; }
    public Gender Gender { get; set; }
    public int Phone { get; set; }
    public Person? Person { get; set; }
    public ICollection<Output>? Outputs { get; set; }
}
