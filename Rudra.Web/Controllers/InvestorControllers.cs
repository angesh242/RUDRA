using Microsoft.AspNetCore.Mvc;
using Rudra.Core.Models;
using Rudra.Services.Services;

namespace RUDRA.Rudra.Web.Controllers
{
    public class InvestorControllers : Controller
    {
        private readonly IInvestorService _service;

        public InvestorControllers(IInvestorService service)
        {
            _service = service;
        }

        // GET: Account
        public IActionResult Index()
        {
            var investors = _service.GetAll();
            return View(investors);
        }

        // GET: Account/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var investors = _service.GetById(id.Value);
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
                _service.Create(investors);
                return RedirectToAction(nameof(Index));
            }
            return View(investors);
        }

        // GET: Account/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var investor = _service.GetById(id.Value);
            if (investor == null)
                return NotFound();

            return View(investor);
        }

        // POST: Account/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Investor investor)
        {
            if (id != investor.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _service.Update(investor);
                return RedirectToAction(nameof(Index));
            }
            return View(investor);
        }

        // GET: Account/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var investor = _service.GetById(id.Value);
            if (investor == null)
                return NotFound();

            return View(investor);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
