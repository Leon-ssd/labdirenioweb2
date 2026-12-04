using System.Security.Cryptography.X509Certificates;
using AppBackend.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AppBackend.Data;
public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
    public DbSet<BudgetLine> BudgetLines => Set<BudgetLine>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<ArticleEntity> ArticleEntitys => Set<ArticleEntity>();
    public DbSet<Balance> Balances => Set<Balance>();
    public DbSet<Entity> Entitys => Set<Entity>();
    public DbSet<Input> Inputs => Set<Input>();
    public DbSet<InputDetail> InputDetails => Set<InputDetail>();
    public DbSet<Output> Outputs => Set<Output>();
    public DbSet<OutputDetail> OutputDetails => Set<OutputDetail>();
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<BudgetLine> ().ToTable("budget_lines") ;
        modelBuilder.Entity<Customer> ().ToTable("customers") ;
        modelBuilder.Entity<Article> ().ToTable("articles") ;
        modelBuilder.Entity<ArticleEntity> ().ToTable("article_entitys") ;
        modelBuilder.Entity<Balance> ().ToTable("balances") ;
        modelBuilder.Entity<Entity> ().ToTable("entitys") ;
        modelBuilder.Entity<Input> ().ToTable("inputs") ;
        modelBuilder.Entity<InputDetail> ().ToTable("input_details") ;
        modelBuilder.Entity<Output> ().ToTable("outputs") ;
        modelBuilder.Entity<OutputDetail> ().ToTable("output_details") ;
        modelBuilder.Entity<Person> ().ToTable("people") ;
        modelBuilder.Entity<Supplier> ().ToTable("suppliers") ;
        modelBuilder.Entity<User> ().ToTable("users") ;

        modelBuilder.Entity<BudgetLine>(entity =>
        {
            entity.Property(p => p.DependsOn).HasColumnName("depends_of"); 
               
            entity.HasOne(e => e.ParentBugetLline)
            .WithMany(e => e.SubBudgetLine)
            .HasForeignKey(e => e.DependsOn)
            .OnDelete(DeleteBehavior.Restrict);
            
        });

        modelBuilder.Entity<Article>(entity =>
        {
            entity.Property(e=> e.BudgetLineId).HasColumnName("budget_line_id");
            entity.HasOne(e => e.BudgetLine)
            .WithMany(e => e.Articles)
            .HasForeignKey(e => e.BudgetLineId)
            .OnDelete(DeleteBehavior.Restrict);
           // entity.HasOne
        });

        modelBuilder.Entity<ArticleEntity>(entity =>
        {
            entity.Property(e=>e.ArticleId).HasColumnName("article_id");
            entity.Property(e=>e.EntityId).HasColumnName("entity_id");

            entity.HasIndex(e => new {e.ArticleId,e.EntityId});

            entity.HasOne(e => e.Article)
            .WithMany(e => e.ArticleEntities)
            .HasForeignKey(e =>e.ArticleId)
            .OnDelete(DeleteBehavior.Restrict);


            entity.HasOne(e=>e.Entity)
                .WithMany(e=>e.ArticleEntities)
                .HasForeignKey(e=> e.EntityId)
                .OnDelete(DeleteBehavior.Restrict);

        });
        modelBuilder.Entity<InputDetail>(entity =>
        {
            //entity.HasIndex(e => e.Id); estara bien ?
            
            entity.HasOne(e => e.ArticleEntity)
                   .WithMany(e => e.InputDetails)
                   .HasForeignKey(e=>e.ArticleEntityId)
                   .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Input)
                  .WithMany(e=> e.InputDetails)
                  .HasForeignKey(e=> e.InputId)
                  .OnDelete(DeleteBehavior.Restrict);

        });
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.HasOne(e => e.Entity)
                  .WithMany(e => e.Users)
                  .HasForeignKey(e => e.EntityId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Person)
            .WithOne(e => e.User)
            .HasForeignKey<User> (e=> e.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
        });

    }
    
}