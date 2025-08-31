using DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public interface ICETService
    {
        public string ValidateUser(string uEmailId, string uPassword);
        public bool RegisterUser(User user);
        public User GetUser(string emailID);
        public bool UpdateUser(User user);
        public bool AddEmployee(Employee employee);
        public bool DeleteEmployee(int id);
        public bool UpdateEmployee(Employee employee);
        public List<Employee> GetEmployees();
        public bool GetEmployeeByID(int id);
        public List<Employee> GetEmployeesByName(string name);
        public List<Employee> GetEmployeesByCompany(string company);

    }
}
