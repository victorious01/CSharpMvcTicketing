using Microsoft.AspNetCore.Mvc;
using TicketingSystem.Models;

namespace TicketingSystem.Controllers
{
    public class IssueController : Controller
    {
        private readonly AppDbContext _context;

        public IssueController(AppDbContext context)
        {
            _context = context;
        }

        // View All
        public IActionResult Index()
        {
            var issues = _context.Issues.ToList();
            return View(issues);
        }

        // Add New Issue (GET)
        public IActionResult Create() 
        {
            return View();
        }

        // Add New Issue (POST)
        [HttpPost]
        public IActionResult Create(TicketData issue)
        {
            if (ModelState.IsValid)
            {
                _context.Issues.Add(issue);
                _context.SaveChanges();
                TempData["Success"] = "Issue created successfully!";
                return RedirectToAction("Index");
            }
            return View(issue);
        }

        // Update Status
        public IActionResult Resolve(int id)
        {
            var issue = _context.Issues.Find(id);
            if (issue != null)
            {
                issue.Status = "Resolved";
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Delete
        public IActionResult Delete(int id)
        {
            var issue = _context.Issues.Find(id);
            if (issue != null)
            {
                _context.Issues.Remove(issue);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
