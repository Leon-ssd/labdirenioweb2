using System.ComponentModel.DataAnnotations;

namespace AppBackend.Models;
public class BudgetLine : BaseEntity
{
    public int Id{get;set;}
    public int Code{get;set;}
    public string? Name{get;set;}
    public int? DependsOn{get;set;}
    
    public BudgetLine? ParentBugetLline{get;set;}
    public ICollection<BudgetLine>? SubBudgetLine{get;set;}
    public ICollection<Article>? Articles{get;set;}

}