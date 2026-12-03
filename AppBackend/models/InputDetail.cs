namespace AppBackend.Models;

public class InputDetail : BaseEntity
{
    public int Id { get; set; }
    public int InputId { get; set; }
    public int ArticleEntityId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public Input? Input { get; set; }
    public ArticleEntity? ArticleEntity { get; set; }
    public Balance? Balance { get; set; }
}
