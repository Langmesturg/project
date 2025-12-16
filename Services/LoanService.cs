using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public class LoanService : ILoanService
    {
        private readonly LibraryContext _context;
        private readonly IBookService _bookService;

        public LoanService(LibraryContext context, IBookService bookService)
        {
            _context = context;
            _bookService = bookService;
        }

        public async Task<IEnumerable<Loan>> GetAllLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                    .ThenInclude(b => b.Author)
                .Include(l => l.Member)
                .ToListAsync();
        }

        public async Task<Loan?> GetLoanByIdAsync(int id)
        {
            return await _context.Loans
                .Include(l => l.Book)
                    .ThenInclude(b => b.Author)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Loan> CreateLoanAsync(Loan loan)
        {
            // Validate book availability
            if (!await _bookService.IsBookAvailableAsync(loan.BookId))
            {
                throw new InvalidOperationException("Book is not available for loan.");
            }

            // Validate member doesn't have overdue loans
            if (await HasMemberOverdueLoansAsync(loan.MemberId))
            {
                throw new InvalidOperationException("Member has overdue loans.");
            }

            loan.LoanDate = DateTime.Now;
            loan.Status = LoanStatus.Active;

            _context.Loans.Add(loan);

            // Decrease available copies
            var availableCopies = await _bookService.GetAvailableCopiesAsync(loan.BookId);
            await _bookService.UpdateBookCopiesAsync(loan.BookId, availableCopies - 1);

            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<Loan> UpdateLoanAsync(Loan loan)
        {
            _context.Loans.Update(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<bool> DeleteLoanAsync(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan == null)
            {
                return false;
            }

            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReturnBookAsync(int loanId)
        {
            var loan = await GetLoanByIdAsync(loanId);
            if (loan == null || loan.Status != LoanStatus.Active)
            {
                return false;
            }

            loan.ReturnDate = DateTime.Now;
            loan.Status = LoanStatus.Returned;

            // Calculate fine if overdue
            if (loan.ReturnDate > loan.DueDate)
            {
                loan.FineAmount = CalculateFineAsync(loanId).Result;
            }

            // Increase available copies
            var availableCopies = await _bookService.GetAvailableCopiesAsync(loan.BookId);
            await _bookService.UpdateBookCopiesAsync(loan.BookId, availableCopies + 1);

            await UpdateLoanAsync(loan);
            return true;
        }

        public async Task<IEnumerable<Loan>> GetLoansByMemberAsync(int memberId)
        {
            return await _context.Loans
                .Include(l => l.Book)
                    .ThenInclude(b => b.Author)
                .Include(l => l.Member)
                .Where(l => l.MemberId == memberId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetOverdueLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                    .ThenInclude(b => b.Author)
                .Include(l => l.Member)
                .Where(l => l.Status == LoanStatus.Active && l.DueDate < DateTime.Now)
                .ToListAsync();
        }

        public async Task<int> GetActiveLoansCountAsync()
        {
            return await _context.Loans.CountAsync(l => l.Status == LoanStatus.Active);
        }

        public async Task<decimal> CalculateFineAsync(int loanId)
        {
            var loan = await GetLoanByIdAsync(loanId);
            if (loan == null || loan.ReturnDate == null || loan.ReturnDate <= loan.DueDate)
            {
                return 0;
            }

            var daysOverdue = (loan.ReturnDate.Value - loan.DueDate).Days;
            return daysOverdue * 0.50m; // $0.50 per day fine
        }

        public async Task<bool> HasMemberOverdueLoansAsync(int memberId)
        {
            return await _context.Loans
                .AnyAsync(l => l.MemberId == memberId && l.Status == LoanStatus.Overdue);
        }
    }
}
