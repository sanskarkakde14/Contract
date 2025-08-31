using DataAccess.Repository;
using Microsoft.AspNetCore.Mvc;
using DataAccess.Models;
using CET.Models;
namespace CET.Controllers
{
    public class CETController : Controller
    {
        private readonly ICETService _cetService;
        public CETController(ICETService cetService)
        {
            _cetService = cetService;
        }
        public IActionResult ListAllEmployees()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")) || string.IsNullOrEmpty(HttpContext.Session.GetString("UserPassword")))
            {
                return RedirectToAction("AuthenticateUser", "User");
            }
            var emp = _cetService.GetEmployees();
            return View(emp);
        }
        public IActionResult AddEmployee()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddEmployee(EmployeeViewmodel employee)
        {
            if (ModelState.IsValid)
            {
                Employee emp = new Employee();

                emp.Employee_Full_Name = employee.Employee_Full_Name;
                emp.Employee_Career_Level = employee.Employee_Career_Level;
                emp.Employee_Experience = employee.Employee_Experience;
                emp.Employee_Company = employee.Employee_Company;
                emp.Employee_Address = employee.Employee_Address;
                emp.Employee_Phone = employee.Employee_Phone;
                emp.Employee_Join_Date = employee.Employee_Join_Date;
                emp.Employee_Skill = employee.Employee_Skill;
                emp.Offshore_End_Date = employee.Offshore_End_Date;
                emp.Offshore_Start_Date = employee.Offshore_Start_Date;


                var isAdded = _cetService.AddEmployee(emp);
                if (isAdded)
                {
                    TempData["msg"] = "Employee Added Successfully";
                    return RedirectToAction("ListAllEmployees");
                }
                else
                {
                    TempData["msg"] = "Failed to Add Employee";
                }
            }
            return View();
        }
        public IActionResult UpdateEmployee(int id)
        {
            var emp = _cetService.GetEmployees().FirstOrDefault(e => e.Employee_ID == id);
            if (emp != null)
            {
                var ViewModel = new EmployeeViewmodel();
                ViewModel.Employee_ID = emp.Employee_ID;
                ViewModel.Employee_Full_Name = emp.Employee_Full_Name;
                ViewModel.Employee_Career_Level = emp.Employee_Career_Level;
                ViewModel.Employee_Experience = emp.Employee_Experience;
                ViewModel.Employee_Company = emp.Employee_Company;
                ViewModel.Employee_Address = emp.Employee_Address;
                ViewModel.Employee_Phone = emp.Employee_Phone;
                ViewModel.Employee_Join_Date = emp.Employee_Join_Date;
                ViewModel.Employee_Skill = emp.Employee_Skill;
                ViewModel.Offshore_End_Date = emp.Offshore_End_Date;
                ViewModel.Offshore_Start_Date = emp.Offshore_Start_Date;
                return View(ViewModel);
            }
            else
            {
                return RedirectToAction("ListAllEmployees");
            }
        }
        [HttpPost]
        public IActionResult UpdateEmployee(EmployeeViewmodel employee)
        {
            if (ModelState.IsValid)
            {
                var emp = _cetService.GetEmployees().FirstOrDefault(e => e.Employee_ID == employee.Employee_ID);
                emp.Employee_Full_Name = employee.Employee_Full_Name;
                emp.Employee_Career_Level = employee.Employee_Career_Level;
                emp.Employee_Experience = employee.Employee_Experience;
                emp.Employee_Company = employee.Employee_Company;
                emp.Employee_Address = employee.Employee_Address;
                emp.Employee_Phone = employee.Employee_Phone;
                emp.Employee_Join_Date = employee.Employee_Join_Date;
                emp.Employee_Skill = employee.Employee_Skill;
                emp.Offshore_End_Date = employee.Offshore_End_Date;
                emp.Offshore_Start_Date = employee.Offshore_Start_Date;
                emp.Offshore_End_Date = employee.Offshore_End_Date;
                var isUpdated = _cetService.UpdateEmployee(emp);
                if (isUpdated)
                {
                    TempData["msg"] = "Employee Updated Successfully";
                    return RedirectToAction("ListAllEmployees");
                }
                else
                {
                    TempData["msg"] = "Failed to Update Employee";
                }
            }
            return View();
        }
        public IActionResult DeleteEmployee(int id)
        {
            if (_cetService.GetEmployeeByID(id))
            {
                var emp = _cetService.GetEmployees().FirstOrDefault(e => e.Employee_ID == id);
                var ViewModel = new EmployeeViewmodel();
                ViewModel.Employee_Full_Name = emp.Employee_Full_Name;
                ViewModel.Employee_Career_Level = emp.Employee_Career_Level;
                ViewModel.Employee_Experience = emp.Employee_Experience;
                ViewModel.Employee_Company = emp.Employee_Company;
                ViewModel.Employee_Address = emp.Employee_Address;
                ViewModel.Employee_Phone = emp.Employee_Phone;
                ViewModel.Employee_Join_Date = emp.Employee_Join_Date;
                ViewModel.Employee_Skill = emp.Employee_Skill;
                ViewModel.Offshore_End_Date = emp.Offshore_End_Date;
                ViewModel.Offshore_Start_Date = emp.Offshore_Start_Date;


                return View(ViewModel);
            }
            return RedirectToAction("ListAllEmployees");
        }
        [HttpPost]
        public IActionResult DeleteEmployeeConfirm(int id)
        {
            var isDeleted = _cetService.DeleteEmployee(id);
            if (isDeleted)
            {
                TempData["msg"] = "Employee Deleted Successfully";
            }
            else
            {
                TempData["msg"] = "Failed to Delete Employee";
            }
            return RedirectToAction("ListAllEmployees");
        }
        public IActionResult DetailEmployee(int id)
        {
            if (_cetService.GetEmployeeByID(id))
            {
                var emp = _cetService.GetEmployees().FirstOrDefault(e => e.Employee_ID == id);
                var ViewModel = new EmployeeViewmodel();
                ViewModel.Employee_Full_Name = emp.Employee_Full_Name;
                ViewModel.Employee_Career_Level = emp.Employee_Career_Level;
                ViewModel.Employee_Experience = emp.Employee_Experience;
                ViewModel.Employee_Company = emp.Employee_Company;
                ViewModel.Employee_Address = emp.Employee_Address;
                ViewModel.Employee_Phone = emp.Employee_Phone;
                ViewModel.Employee_Join_Date = emp.Employee_Join_Date;
                ViewModel.Employee_Skill = emp.Employee_Skill;
                ViewModel.Offshore_End_Date = emp.Offshore_End_Date;
                ViewModel.Offshore_Start_Date = emp.Offshore_Start_Date;
                return View(ViewModel);
            }
            else
                return RedirectToAction("ListAllEmployees");
        }
        public IActionResult SearchEmployeeByName()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SearchEmployeeByName(string name)
        {
            if(string.IsNullOrEmpty(name))
            {
                return RedirectToAction("ListAllEmployees");
            }
            var emp = _cetService.GetEmployeesByName(name);
            if(emp!=null && emp.Any()) {                 return View(emp);
            }
            return View("ListAllEmployees", emp);
        }
        public IActionResult SearchEmployeeByCompany()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SearchEmployeeByCompany(string company)
        {
            if (string.IsNullOrEmpty(company))
            {
                return RedirectToAction("ListAllEmployees");
            }
            var emp = _cetService.GetEmployeesByCompany(company);
            if (emp != null && emp.Any())
            {
                return View(emp);
            }
            return View("ListAllEmployees", emp);
        }
    }
}