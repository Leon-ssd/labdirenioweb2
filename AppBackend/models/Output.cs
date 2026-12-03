namespace AppBackend.Models;

public class Output : BaseEntity
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int EntityId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalPrice { get; set; }
    public Customer? Customer { get; set; }
    public Entity? Entity { get; set; }
    public ICollection<OutputDetail>? OutputDetails { get; set; }
}
