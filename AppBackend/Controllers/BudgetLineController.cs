using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using AppBackend.Data;
using AppBackend.Models;

namespace AppBackend.Controllers;
//http://localhost:5126/api/v1/BudgetLine
[ApiController]
[Route("api/v1/[controller]")]
public class BudgetLineController : ControllerBase
{
    private AppDbContext context;
    public BudgetLineController(AppDbContext context)
    {
        this.context = context;
    }
    [HttpGet]
    public async Task<IEnumerable<BudgetLine>> GetAll()
    {   
        var data = await context.BudgetLines.ToListAsync();

        return data;
    }
    [HttpGet("{id}")]
    public async Task<BudgetLine> GetAll(int id)
    {
        BudgetLine? budget = await context.BudgetLines.FindAsync(id);
        if(budget!= null)
        {
            return budget;

        }
        else
        {
            return new BudgetLine();
        }
    }

}