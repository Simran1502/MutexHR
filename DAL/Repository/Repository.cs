using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class Repository : IRepository
    {
        private readonly EmployeeContext _context;

        public Repository(EmployeeContext context)
        {
            _context = context;
        }

        public bool Authenticate(Admin admin)
        {
            return _context.Admins.Any(a =>
                a.UserName == admin.UserName &&
                a.Password == admin.Password);
        }

        public bool AddEmployee(Employee newEmployee)
        {
            _context.Employees.Add(newEmployee);
            _context.SaveChanges();
            return true;
        }

        public Employee GetDetails(int id)
        {
            return _context.Employees.Find(id);
        }

        public List<Employee> GetEmployees()
        {
            return _context.Employees.ToList();
        }
    }
}
