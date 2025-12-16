using LibraryManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data
{
    public class LibraryContext : IdentityDbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Author> Authors { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<Member> Members { get; set; } = null!;
        public DbSet<Loan> Loans { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed initial data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Fiction", Description = "Fictional literature" },
                new Category { Id = 2, Name = "Non-Fiction", Description = "Non-fictional literature" },
                new Category { Id = 3, Name = "Science Fiction", Description = "Science fiction literature" },
                new Category { Id = 4, Name = "Biography", Description = "Biographical works" }
            );

            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "George", LastName = "Orwell", Biography = "English novelist and essayist" },
                new Author { Id = 2, FirstName = "Jane", LastName = "Austen", Biography = "English novelist" },
                new Author { Id = 3, FirstName = "Isaac", LastName = "Asimov", Biography = "American writer and professor of biochemistry" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "1984", AuthorId = 1, CategoryId = 3, ISBN = "978-0451524935", TotalCopies = 5, AvailableCopies = 3 },
                new Book { Id = 2, Title = "Pride and Prejudice", AuthorId = 2, CategoryId = 1, ISBN = "978-0486284736", TotalCopies = 3, AvailableCopies = 2 },
                new Book { Id = 3, Title = "Foundation", AuthorId = 3, CategoryId = 3, ISBN = "978-0553293357", TotalCopies = 4, AvailableCopies = 4 }
            );
        }
    }
}
