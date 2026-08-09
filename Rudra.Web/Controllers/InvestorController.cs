using Microsoft.AspNetCore.Mvc;
using Rudra.Core.Models;
using Rudra.Services.Services;
using RUDRA.Models.DBContext;
using System.Reflection;

namespace Rudra.Web.Controllers
{
    public class InvestorController : Controller
    {
        private readonly IInvestorService _service;
        private readonly IEmployeeService _employeeService;
        private readonly ApplicationDBContext _commonDb;

        public InvestorController(IInvestorService service, IEmployeeService employeeService, ApplicationDBContext commonDb)
        {
            _service = service;
            _employeeService = employeeService;
            _commonDb = commonDb;
        }

        public IActionResult Index()
        {
            var investors = _service.GetAll().ToList();

            try
            {
                var currentUser = Request.Cookies["_user"];
                if (!string.IsNullOrEmpty(currentUser))
                {
                    // find employee by cookie user id
                    var emp = _employeeService.GetAll().FirstOrDefault(e => e.UserId == currentUser);
                    if (emp != null)
                    {
                        // determine if admin / super user
                        var role = _commonDb.Role.FirstOrDefault(r => r.rid == emp.RId);
                        var roleName = role?.role_name?.Trim().ToLower() ?? string.Empty;
                        if (roleName == "admin" || roleName == "super user" || roleName == "superuser" || roleName == "super_user" || emp.RId == 1 || emp.RId == 2)
                        {
                            return View(investors);
                        }

                        // for non-admins try to filter investors by area property if present
                        var empArea = GetFirstAvailablePropertyValue(emp, "area_id", "AreaId", "areaId", "Area");
                        if (empArea != null)
                        {
                            investors = investors.Where(inv =>
                            {
                                var invArea = GetFirstAvailablePropertyValue(inv, "area_id", "AreaId", "areaId", "Area");
                                return invArea != null && invArea.ToString() == empArea.ToString();
                            }).ToList();
                        }
                    }
                }
            }
            catch
            {
                // ignore and return unfiltered list on error
            }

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
        public IActionResult Create(Investors investor)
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
        public IActionResult Edit(int id, Investors investor)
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

        private object? GetFirstAvailablePropertyValue(object obj, params string[] names)
        {
            if (obj == null) return null;
            var t = obj.GetType();
            foreach (var n in names)
            {
                var p = t.GetProperty(n, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (p != null)
                {
                    return p.GetValue(obj);
                }
            }
            return null;
        }
    }
}
