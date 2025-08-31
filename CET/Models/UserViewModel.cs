using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET.Models
{
    public class UserViewModel
    {
       
       public int User_ID { get; set; }
        [Required(ErrorMessage = "First Name is required")]
        [DataType(DataType.Text)]
        public string User_First_Name { get; set; }
        [Required(ErrorMessage = "Last Name is required")]
        [DataType(DataType.Text)]
        public string User_LastName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string User_Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string User_Password { get; set; }
    }
}
