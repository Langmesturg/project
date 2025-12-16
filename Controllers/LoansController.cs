using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class LoansController : Controller
    {
        private readonly LibraryContext _context;

        public LoansController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Loans
        public async Task<IActionResult> Index(string searchString, LoanStatus? status)
        {
            var loans = _context.Loans
                .Include(l => l.Book)
                    .ThenInclude(b => b.Author)
                .Include(l => l.Member)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                loans = loans.Where(l => l.Book.Title.Contains(searchString) ||
                                        l.Member.FirstName.Contains(searchString) ||
                                        l.Member.LastName.Contains(searchString));
            }

            if (status.HasValue)
            {
                loans = loans.Where(l => l.Status == status.Value);
            }

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentStatus"] = status;

            // Update overdue loans
            await UpdateOverdueLoans();

            return View(await loans.OrderByDescending(l => l.LoanDate).ToListAsync());
        }

        // GET: Loans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loan = await _context.Loans
                .Include(l => l.Book)
                    .ThenInclude(b => b.Author)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (loan == null)
            {
                return NotFound();
            }

            return View(loan);
        }

        // GET: Loans/Create
        public async Task<IActionResult> Create()
        {
            // Only show books that have available copies
            var availableBooks = await _context.Books
                .Include(b => b.Author)
                .Where(b => b.AvailableCopies > 0)
                .ToListAsync();

            var activeMembers = await _context.Members
                .Where(m => m.IsActive)
                .ToListAsync();

            ViewBag.Books = new SelectList(availableBooks.Select(b => new
            {
                Id = b.Id,
                Title = $"{b.Title} by {b.Author.FullName} ({b.AvailableCopies} available)"
            }), "Id", "Title");

            ViewBag.Members = new SelectList(activeMembers, "Id", "FullName");

            return View();
        }

        // POST: Loans/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,MemberId,DueDate,Notes")] Loan loan)
        {
            if (ModelState.IsValid)
            {
                // Check if book is available
                var book = await _context.Books.FindAsync(loan.BookId);
                if (book == null || book.AvailableCopies <= 0)
                {
                    ModelState.AddModelError("BookId", "This book is not available for loan.");
                }
                else
                {
                    // Check if member has any overdue loans
                    var memberOverdueLoans = await _context.Loans
                        .Where(l => l.MemberId == loan.MemberId && l.Status == LoanStatus.Overdue)
                        .CountAsync();

                    if (memberOverdueLoans > 0)
                    {
                        ModelState.AddModelError("MemberId", "This member has overdue loans and cannot borrow books.");
                    }
                    else
                    {
                        loan.LoanDate = DateTime.Now;
                        loan.Status = LoanStatus.Active;

                        // Decrease available copies
                        book.AvailableCopies--;
                        _context.Update(book);
                        _context.Add(loan);
                        await _context.SaveChangesAsync();

                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            // Repopulate dropdowns
            var availableBooks = await _context.Books
                .Include(b => b.Author)
                .Where(b => b.AvailableCopies > 0)
                .ToListAsync();

            var activeMembers = await _context.Members
                .Where(m => m.IsActive)
                .ToListAsync();

            ViewBag.Books = new SelectList(availableBooks.Select(b => new
            {
                Id = b.Id,
                Title = $"{b.Title} by {b.Author.FullName} ({b.AvailableCopies} available)"
            }), "Id", "Title", loan.BookId);

            ViewBag.Members = new SelectList(activeMembers, "Id", "FullName", loan.MemberId);

            return View(loan);
        }

        // GET: Loans/Return/5
        public async Task<IActionResult> Return(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loan = await _context.Loans
                .Include(l => l.Book)
                    .ThenInclude(b => b.Author)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (loan == null || loan.Status != LoanStatus.Active)
            {
                return NotFound();
            }

            return View(loan);
        }

        // POST: Loans/Return/5
        [HttpPost, ActionName("Return")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnConfirmed(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan != null && loan.Status == LoanStatus.Active)
            {
                loan.ReturnDate = DateTime.Now;
                loan.Status = LoanStatus.Returned;

                // Check for overdue and calculate fine
                if (loan.ReturnDate > loan.DueDate)
                {
                    var daysOverdue = (loan.ReturnDate.Value - loan.DueDate).Days;
                    loan.FineAmount = daysOverdue * 0.50m; // $0.50 per day fine
                }

                // Increase available copies
                if (loan.Book != null)
                {
                    loan.Book.AvailableCopies++;
                    _context.Update(loan.Book);
                }

                _context.Update(loan);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task UpdateOverdueLoans()
        {
            var overdueLoans = await _context.Loans
                .Where(l => l.Status == LoanStatus.Active && l.DueDate < DateTime.Now)
                .ToListAsync();

            foreach (var loan in overdueLoans)
            {
                loan.Status = LoanStatus.Overdue;
                _context.Update(loan);
            }

            await _context.SaveChangesAsync();
        }

        private bool LoanExists(int id)
        {
            return _context.Loans.Any(e => e.Id == id);
        }
    }
}
