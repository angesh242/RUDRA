using Microsoft.AspNetCore.Mvc;
using Rudra.Core.Models;
using Rudra.Services.Services;
using RUDRA.Core.Models;
using RUDRA.Models.DBContext;
using System.Linq;

namespace Rudra.Web.Controllers
{
    public class GrahakController : Controller
    {
        private readonly IGrahakService _service;
        private readonly IEmployeeService _employeeService;
        private readonly ApplicationDBContext _commonDb;

        public GrahakController(IGrahakService service, IEmployeeService employeeService, ApplicationDBContext commonDb)
        {
            _service = service;
            _employeeService = employeeService;
            _commonDb = commonDb;
        }

        public IActionResult Index()
        {
            var list = _service.GetAll().ToList();

            try
            {
                var currentUser = Request.Cookies["_user"];
                if (!string.IsNullOrEmpty(currentUser))
                {
                    var emp = _employeeService.GetAll().FirstOrDefault(e => e.UserId == currentUser);
                    if (emp != null)
                    {
                        // check role
                        var role = _commonDb.Role.FirstOrDefault(r => r.rid == emp.RId);
                        var roleName = role?.role_name?.Trim().ToLower() ?? string.Empty;
                        if (roleName == "admin" || roleName == "super user" || roleName == "superuser" || roleName == "super_user" || emp.RId == 1 || emp.RId == 2)
                        {
                            return View(list);
                        }

                        // non-admin: get employee city id via common property names
                        var empCityObj = GetFirstAvailablePropertyValue(emp, "cityid", "CityId", "city_id", "City");
                        if (empCityObj != null && int.TryParse(empCityObj.ToString(), out var empCity))
                        {
                            list = list.Where(g => g.cityid == empCity).ToList();
                        }
                    }
                }
            }
            catch
            {
                // ignore errors and fall back to unfiltered list
            }

            return View(list);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var g = _service.GetById(id.Value);
            if (g == null) return NotFound();
            return View(g);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Grahak g)
        {
            if (ModelState.IsValid)
            {
                _service.Create(g);
                return RedirectToAction(nameof(Index));
            }
            return View(g);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var g = _service.GetById(id.Value);
            if (g == null) return NotFound();
            return View(g);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Grahak g)
        {
            if (id != g.Gid) return NotFound();
            if (ModelState.IsValid)
            {
                _service.Update(g);
                return RedirectToAction(nameof(Index));
            }
            return View(g);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var g = _service.GetById(id.Value);
            if (g == null) return NotFound();
            return View(g);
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
