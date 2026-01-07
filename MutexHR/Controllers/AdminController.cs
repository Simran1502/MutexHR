using DAL;
using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using MutexHR.Models;

namespace MutexHR.Controllers
{
    public class AdminController : Controller
    {
        private readonly IRepository _repo;

        public AdminController(IRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Admins userDetail)
        {
            if (!ModelState.IsValid)
                return View();

            var admin = new Admin
            {
                UserName = userDetail.UserName,
                Password = userDetail.Password
            };

            if (_repo.Authenticate(admin))
                return RedirectToAction("Create");

            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employees model)
        {
            if (!ModelState.IsValid)
                return View();

            var emp = new Employee
            {
                EmpName = model.EmpName,
                EmpDept = model.EmpDept,
                EmpEmail = model.EmpEmail,
                Salary = model.Salary
            };

            _repo.AddEmployee(emp);
            return RedirectToAction("Show");
        }

        public IActionResult Show()
        {
            var list = _repo.GetEmployees();
            return View(list);
        }

        public IActionResult MoreDetails(int id)
        {
            var emp = _repo.GetDetails(id);
            return View(emp);
        }
    }
}
