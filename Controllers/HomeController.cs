using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly LibraryContext _context;

        public HomeController(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dashboardData = new
            {
                TotalBooks = await _context.Books.SumAsync(b => b.TotalCopies),
                AvailableBooks = await _context.Books.SumAsync(b => b.AvailableCopies),
                TotalMembers = await _context.Members.CountAsync(),
                ActiveLoans = await _context.Loans.CountAsync(l => l.Status == LoanStatus.Active),
                RecentBooks = await _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.Category)
                    .OrderByDescending(b => b.Id)
                    .Take(5)
                    .ToListAsync()
            };

            ViewBag.TotalBooks = dashboardData.TotalBooks;
            ViewBag.AvailableBooks = dashboardData.AvailableBooks;
            ViewBag.TotalMembers = dashboardData.TotalMembers;
            ViewBag.ActiveLoans = dashboardData.ActiveLoans;

            return View(dashboardData.RecentBooks);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
