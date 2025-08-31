using DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DataAccess.Repository
{
    public class CETService : ICETService
    {
        ApplicationDbContext _context=new ApplicationDbContext();
        public bool AddEmployee(Employee employee)
        {
            var e= _context.Employees.Add(employee);
            _context.SaveChanges();
            if (e != null) {return true;}
            else return false;
        }

        public bool DeleteEmployee(int id)
        {
            var e = _context.Employees.Find(id);
            if (e != null) 
            {
                _context.Employees.Remove(e);
                _context.SaveChanges();
                return true;
            }
            else return false;          
        }

        public bool GetEmployeeByID(int id)
        {
            var emp= _context.Employees.FirstOrDefault(i=>i.Employee_ID==id);
            if (emp != null)
            {
                return true;
            }
            return false;
        }

        public List<Employee> GetEmployees()
        {
           return _context.Employees.ToList();
        }

        public User GetUser(string emailID)
        {
            return _context.Users.FirstOrDefault(u=>u.User_Email==emailID);
        }

        public bool RegisterUser(User user)
        {
            var usr= _context.Users.Add(user);
            if (usr != null)
            {
                _context.SaveChanges();
                return true;
            }
            else return false;
        }

        public bool UpdateEmployee(Employee employee)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
            return true;
        }

        public bool UpdateUser(User user)
        {
            _context.Users.Update(user);    
            _context.SaveChanges();
            return true;
        }

        public string ValidateUser(string uEmailId, string uPassword)
        {
            var user=_context.Users.FirstOrDefault(u=>u.User_Email==uEmailId && u.User_Password==uPassword);
            if (user != null)
            {
                return user.User_Email;
            }
            else
            {
                return "Invalid User";
            }
        }
        public List<Employee> GetEmployeesByName(string name)
        {
            return _context.Employees.Where(e => e.Employee_Full_Name.Contains(name)).ToList();
        }
        public List<Employee> GetEmployeesByCompany(string company)
        {
            return _context.Employees.Where(e => e.Employee_Company.Contains(company)).ToList();
        }
    }
}
