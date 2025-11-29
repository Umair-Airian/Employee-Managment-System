using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Mnagment_System
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string? Name { get; set; }
        public string? FatherName { get; set; }
        public string ? CNIC { get; set; }
        public string? desig { get; set; }
        public decimal ? salary { get; set; }
        public string? Depart { get; set; }
        public DateTime HireDate { get; set; }



    }
}
