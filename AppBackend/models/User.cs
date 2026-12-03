namespace AppBackend.Models;

public class User : BaseEntity
{
    public int Id { get; set; }
    public int EntityId { get; set; }
    public int PersonId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public Entity? Entity { get; set; }
    public Person? Person { get; set; }
}
