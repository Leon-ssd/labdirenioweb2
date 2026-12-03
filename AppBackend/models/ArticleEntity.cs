namespace AppBackend.Models;

public class ArticleEntity : BaseEntity
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public int EntityId { get; set; }
    public int Stock { get; set; }
    public Article? Article { get; set; }
    public Entity? Entity { get; set; }
    public ICollection<InputDetail>? InputDetails { get; set; }
}
