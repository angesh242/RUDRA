using Microsoft.AspNetCore.Mvc;
using RUDRA.Models;
using RUDRA.Models.DBContext;

namespace RUDRA.Controllers
{
    public class InvestorControllers : Controller
    {
        private readonly ApplicationDBContext _context;

        public InvestorControllers(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: Account
        public IActionResult Index()
        {
            var investors = _context.Investor.ToList();
            return View(investors);
        }

        // GET: Account/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var investors = _context.Investor.FirstOrDefault(a => a.investorId == id);
            if (investors == null)
                return NotFound();

            return View(investors);
        }

        // GET: Account/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Investor investors)
        {
            if (ModelState.IsValid)
            {
                _context.Investor.Add(investors);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(investors);
        }

        // GET: Account/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var investor = _context.Investor.FirstOrDefault(a => a.investorId == id);
            if (investor == null)
                return NotFound();

            return View(investor);
        }

        // POST: Account/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Investor investor)
        {
            if (id != investor.investorId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Investor.Update(investor);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(investor);
        }

        // GET: Account/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var investor = _context.Investor.FirstOrDefault(a => a.investorId == id);
            if (investor == null)
                return NotFound();

            return View(investor);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var investor = _context.Investor.FirstOrDefault(a => a.investorId == id);
            if (investor != null)
            {
                _context.Investor.Remove(investor);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
