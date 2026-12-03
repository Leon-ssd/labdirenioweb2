namespace AppBackend.Models;

public class OutputDetail : BaseEntity
{
    public int Id { get; set; }
    public int OutputId { get; set; }
    public int BalanceId { get; set; }
    public int Quantity { get; set; }
    public DateTime PurchaseDate { get; set; }
    public Output? Output { get; set; }
    public Balance? Balance { get; set; }
}
