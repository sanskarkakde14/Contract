using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class User
    {
        [Key]
       public int User_ID { get; set; }
       public string User_First_Name { get; set; }
       public string User_LastName { get; set; }
       public string User_Email { get; set; }
       public string User_Password { get; set; }
    }
}
