using Microsoft.EntityFrameworkCore;
using CodeSnippetLibrary.Models;

namespace CodeSnippetLibrary.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Snippet> Snippets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Snippet>().HasData(
                new Snippet
                {
                    Id = 1,
                    Title = "Hello World in C#",
                    Description = "Basic C# console application",
                    Code = "using System;\n\nclass Program\n{\n    static void Main()\n    {\n        Console.WriteLine(\"Hello, World!\");\n    }\n}",
                    Language = "C#",
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    Author = "System",
                    IsPublic = true
                },
                new Snippet
                {
                    Id = 2,
                    Title = "JavaScript Fibonacci",
                    Description = "Fibonacci sequence implementation",
                    Code = "function fibonacci(n) {\n    if (n <= 1) return n;\n    return fibonacci(n - 1) + fibonacci(n - 2);\n}\n\nconsole.log(fibonacci(10));",
                    Language = "JavaScript",
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    Author = "System",
                    IsPublic = true
                }
            );
        }
    }
}