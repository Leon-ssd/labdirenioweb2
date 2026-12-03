namespace AppBackend.Models;

public class Article : BaseEntity
{
    public int Id { get; set; }
    public int BudgetLineId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public BudgetLine? BudgetLine { get; set; }
    public ICollection<ArticleEntity>? ArticleEntities { get; set; }
}
