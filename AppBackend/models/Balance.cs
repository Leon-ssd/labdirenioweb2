namespace AppBackend.Models;

public class Balance : BaseEntity
{
    public int Id { get; set; }
    public int InputDetailId { get; set; }
    public int Quantity { get; set; }
    public InputDetail? InputDetail { get; set; }
    public ICollection<OutputDetail>? OutputDetails { get; set; }
}
