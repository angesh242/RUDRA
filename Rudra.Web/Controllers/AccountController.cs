using Microsoft.AspNetCore.Mvc;
using RUDRA.Models;
using RUDRA.Models.DBContext;
using System.Linq;
using System.Threading.Tasks;

namespace RUDRA.Rudra.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDBContext _context;

        public AccountController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: Account
        public IActionResult Index()
        {
            var accounts = _context.Account.ToList();
            return View(accounts);
        }

        // GET: Account/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var account = _context.Account.FirstOrDefault(a => a.aid == id);
            if (account == null)
                return NotFound();

            return View(account);
        }

        // GET: Account/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Account account)
        {
            if (ModelState.IsValid)
            {
                _context.Account.Add(account);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(account);
        }

        // GET: Account/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var account = _context.Account.FirstOrDefault(a => a.aid == id);
            if (account == null)
                return NotFound();

            return View(account);
        }

        // POST: Account/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Account account)
        {
            if (id != account.aid)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Account.Update(account);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(account);
        }

        // GET: Account/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var account = _context.Account.FirstOrDefault(a => a.aid == id);
            if (account == null)
                return NotFound();

            return View(account);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var account = _context.Account.FirstOrDefault(a => a.aid == id);
            if (account != null)
            {
                _context.Account.Remove(account);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
