namespace AppBackend.Models;

public class Supplier : BaseEntity
{
    public int Id { get; set; }
    public int Nit { get; set; }
    public string? CompanyName { get; set; }
    public int Phone { get; set; }
    public string? Email { get; set; }
    public ICollection<Input>? Inputs { get; set; }
}
