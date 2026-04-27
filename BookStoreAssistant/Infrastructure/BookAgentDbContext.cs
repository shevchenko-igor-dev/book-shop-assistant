using System.Reflection;
using BookStoreAssistant.Books.Entities;
using BookStoreAssistant.Workflows.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAssistant.Infrastructure;

public class BookAgentDbContext(DbContextOptions<BookAgentDbContext> options) : DbContext(options)
{
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ConversationMessage> Messages { get; set; }
    public DbSet<Book> Books { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}