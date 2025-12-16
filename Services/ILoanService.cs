using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public interface ILoanService
    {
        Task<IEnumerable<Loan>> GetAllLoansAsync();
        Task<Loan?> GetLoanByIdAsync(int id);
        Task<Loan> CreateLoanAsync(Loan loan);
        Task<Loan> UpdateLoanAsync(Loan loan);
        Task<bool> DeleteLoanAsync(int id);
        Task<bool> ReturnBookAsync(int loanId);
        Task<IEnumerable<Loan>> GetLoansByMemberAsync(int memberId);
        Task<IEnumerable<Loan>> GetOverdueLoansAsync();
        Task<int> GetActiveLoansCountAsync();
        Task<decimal> CalculateFineAsync(int loanId);
        Task<bool> HasMemberOverdueLoansAsync(int memberId);
    }
}
