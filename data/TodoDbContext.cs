using Microsoft.EntityFrameworkCore;
using TodoApiPg.Models;

namespace TodoApiPg.Data
{
    public class TodoDbContext : DbContext
    {
        public TodoDbContext(DbContextOptions<TodoDbContext> options)
            : base(options)
        {
        }

        // Table name will be "TodoItems" by default
        public DbSet<TodoItem> TodoItems { get; set; } = null!;
    }
}