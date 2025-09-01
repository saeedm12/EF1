using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework1.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required]
        public string FName { get; set; }
        [Required]
        public string LName { get; set; }

        
        public string? Address { get; set; }

        [Range(10,60)]
        public int Age { get; set; }
        public int Dept_Id { get; set; }



    }
}
