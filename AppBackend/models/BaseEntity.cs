using Mono.TextTemplating;

namespace AppBackend.Models;

public abstract class BaseEntity
{
    public State State{get;set;}
    public string? Slug{get;set;}
   public DateTime CreatedAt{get;set;} = DateTime.Now; 
   public DateTime? UpdatedAt{get;set;}
   public DateTime? DeletedAt{get;set;}

}