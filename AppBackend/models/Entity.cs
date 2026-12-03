namespace AppBackend.Models;

public class Entity : BaseEntity
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int ContactNumber { get; set; }
    public string? Address { get; set; }
    public ICollection<ArticleEntity>? ArticleEntities { get; set; }
    public ICollection<Input>? Inputs { get; set; }
    public ICollection<Output>? Outputs { get; set; }
    public ICollection<User>? Users { get; set; }
}
