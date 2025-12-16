using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Membership Date")]
        public DateTime MembershipDate { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        [Display(Name = "Expiry Date")]
        public DateTime? MembershipExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
