using Microsoft.AspNetCore.Mvc;
using RUDRA.Core.Models;
using RUDRA.Models;
using RUDRA.Models.DBContext;

namespace RUDRA.Rudra.Web.Controllers
{
    public class StateController : Controller
    {
        private readonly ApplicationDBContext _context;

        public StateController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: Account
        public IActionResult Index()
        {
            var states = _context.State.ToList();
            return View(states);
        }

        // GET: Account/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var state = _context.State.FirstOrDefault(a => a.sid == id);
            if (state == null)
                return NotFound();

            return View(state);
        }

        // GET: Account/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(State state)
        {
            if (ModelState.IsValid)
            {
                _context.State.Add(state);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(state);
        }

        // GET: Account/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var state = _context.State.FirstOrDefault(a => a.sid == id);
            if (state == null)
                return NotFound();

            return View(state);
        }

        // POST: Account/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, State state)
        {
            if (id != state.sid)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.State.Update(state);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(state);
        }

        // GET: Account/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var state = _context.State.FirstOrDefault(a => a.sid == id);
            if (state == null)
                return NotFound();

            return View(state);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var state = _context.State.FirstOrDefault(a => a.sid == id);
            if (state != null)
            {
                _context.State.Remove(state);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
