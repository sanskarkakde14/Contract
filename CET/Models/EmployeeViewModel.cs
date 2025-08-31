using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET.Models
{
    public class EmployeeViewmodel
    {
      
        public int Employee_ID { get; set; }
        [Required]
        public string Employee_Full_Name { get; set; }
        [Required]
        public string Employee_Address { get; set; }
        [Required]
        public long Employee_Phone { get; set; }
        [Required]
        public string Employee_Company { get; set; }
        [Required]
        public DateOnly Employee_Join_Date { get; set; }
        [Required]
        public int Employee_Experience { get; set; }
        [Required]
        public string Employee_Career_Level { get; set; }
        [Required]
        public string Employee_Skill { get; set; }
        [Required]
        public DateOnly Offshore_Start_Date { get; set; }
        [Required]
        public DateOnly Offshore_End_Date { get; set; }

    }
}
