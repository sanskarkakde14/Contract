using DataAccess.Repository;
using Microsoft.AspNetCore.Mvc;
using DataAccess.Models;
using CET.Models;
namespace CET.Controllers
{
    public class UserController : Controller
    {
        private readonly ICETService _cetService;
        public UserController(ICETService cetService)
        {
                _cetService=cetService;
        }
        public IActionResult RegisterUser()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegisterUser(UserViewModel user)
        {
            if (ModelState.IsValid)
            {
                User usr = new User();
                usr.User_First_Name = user.User_First_Name;
                usr.User_LastName = user.User_LastName;
                usr.User_Email = user.User_Email;
                usr.User_Password = user.User_Password;

                var isRegistered= _cetService.RegisterUser(usr);
                if (isRegistered)
                {
                    TempData["msg"]="Registration Successful";
                    return RedirectToAction("AuthenticateUser");
                }
                else
                {
                    TempData["msg"]="Registration Failed";
                }
            }
            return View();
        }
        public IActionResult AuthenticateUser()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AuthenticateUser(string email,string password)
        {
            if (ModelState.IsValid)
            {
                var user= _cetService.ValidateUser(email, password);
                if (user != null & user!="Invalid User")
                {
                    HttpContext.Session.SetString("UserEmail", email);
                    HttpContext.Session.SetString("UserPassword", password);
                    return RedirectToAction("ListAllEmployees", "CET");
                }
                else
                {
                    TempData["msg"]="Invalid Credentials";
                }
            }
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("AuthenticateUser");
        }
        
        public IActionResult UpdateUser(int id)
        {
            if (HttpContext.Session.GetString("UserEmail") != null)
            {
                var user = _cetService.GetUser(HttpContext.Session.GetString("UserEmail"));
                if (user != null)
                {
                    UserViewModel usr = new UserViewModel();
                    usr.User_ID = user.User_ID;
                    usr.User_First_Name = user.User_First_Name;
                    usr.User_LastName = user.User_LastName;
                    usr.User_Email = user.User_Email;
                    usr.User_Password = user.User_Password;
                    return View(usr);
                }
                TempData["msg"] = "User Not Found";
                return RedirectToAction("ListAllEmployees", "CET");
            }
            return RedirectToAction("AuthenticateUser");
        }
        [HttpPost]
        public IActionResult UpdateUser(UserViewModel user)
        {
            if (ModelState.IsValid)
            {
                User usr = new User();
                usr.User_ID = user.User_ID;
                usr.User_First_Name = user.User_First_Name;
                usr.User_LastName = user.User_LastName;
                usr.User_Email = user.User_Email;
                usr.User_Password = user.User_Password;
                var isUpdated = _cetService.UpdateUser(usr);
                if (isUpdated)
                {
                    TempData["msg"] = "Update Successful";
                    return RedirectToAction("ListAllEmployees", "CET");
                }
                else
                {
                    TempData["msg"] = "Update Failed";
                }
            }
            return View();
        }

    }
}
