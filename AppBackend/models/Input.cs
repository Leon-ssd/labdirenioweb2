namespace AppBackend.Models;

public class Input : BaseEntity
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public int EntityId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalPrice { get; set; }
    public Supplier? Supplier { get; set; }
    public Entity? Entity { get; set; }
    public ICollection<InputDetail>? InputDetails { get; set; }
}
