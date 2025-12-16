using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int AuthorId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [StringLength(20)]
        public string? ISBN { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Publication Date")]
        public DateTime? PublicationDate { get; set; }

        [StringLength(100)]
        public string? Publisher { get; set; }

        [Range(0, int.MaxValue)]
        public int TotalCopies { get; set; } = 1;

        [Range(0, int.MaxValue)]
        public int AvailableCopies { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        // Navigation properties
        public Author? Author { get; set; }
        public Category? Category { get; set; }
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
