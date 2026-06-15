using Microsoft.AspNetCore.Mvc;
using Rudra.Core.Models;
using Rudra.Services.Services;

namespace Rudra.Web.Controllers
{
    public class InvestorController : Controller
    {
        private readonly IInvestorService _service;

        public InvestorController(IInvestorService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var investors = _service.GetAll();
            return View(investors);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var inv = _service.GetById(id.Value);
            if (inv == null) return NotFound();
            return View(inv);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Investor investor)
        {
            if (ModelState.IsValid)
            {
                _service.Create(investor);
                return RedirectToAction(nameof(Index));
            }
            return View(investor);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var inv = _service.GetById(id.Value);
            if (inv == null) return NotFound();
            return View(inv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Investor investor)
        {
            if (id != investor.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _service.Update(investor);
                return RedirectToAction(nameof(Index));
            }
            return View(investor);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var inv = _service.GetById(id.Value);
            if (inv == null) return NotFound();
            return View(inv);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
