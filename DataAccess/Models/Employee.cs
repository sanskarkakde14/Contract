using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class Employee
    {
        [Key]
        public int Employee_ID { get; set; }
        public string Employee_Full_Name { get; set; }
        public string Employee_Address { get; set; }
        public long Employee_Phone { get; set; }
        public string Employee_Company { get; set; }
        public DateOnly Employee_Join_Date { get; set; }
        public int Employee_Experience { get; set; }
        public string Employee_Career_Level { get; set; }
        public string Employee_Skill { get; set; }
        public DateOnly Offshore_Start_Date { get; set; }
        public DateOnly Offshore_End_Date { get; set; }

    }
}
