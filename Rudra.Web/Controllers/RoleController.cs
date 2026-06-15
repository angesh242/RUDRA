using Microsoft.AspNetCore.Mvc;
using RUDRA.Core.Models;
using RUDRA.Models;
using RUDRA.Models.DBContext;

namespace RUDRA.Rudra.Web.Controllers
{
    public class RoleController : Controller
    {
        private readonly ApplicationDBContext _context;

        public RoleController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: Account
        public IActionResult Index()
        {
            var role = _context.Role.ToList();
            return View(role);
        }

        // GET: Account/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var role = _context.Role.FirstOrDefault(a => a.rid == id);
            if (role == null)
                return NotFound();

            return View(role);
        }

        // GET: Account/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Role role)
        {
            if (ModelState.IsValid)
            {
                _context.Role.Add(role);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(role);
        }

        // GET: Account/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var role = _context.Role.FirstOrDefault(a => a.rid == id);
            if (role == null)
                return NotFound();

            return View(role);
        }

        // POST: Account/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Role role)
        {
            if (id != role.rid)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Role.Update(role);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(role);
        }

        // GET: Account/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var role = _context.Role.FirstOrDefault(a => a.rid == id);
            if (role == null)
                return NotFound();

            return View(role);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var role = _context.Role.FirstOrDefault(a => a.rid == id);
            if (role != null)
            {
                _context.Role.Remove(role);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
