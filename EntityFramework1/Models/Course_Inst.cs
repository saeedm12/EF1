using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework1.Models
{
    public class Course_Inst
    {
        public int ID { get; set; }
        public int Inst_Id { get; set; }
        public int Course_Id { get; set; }
        public string? Evaluate {  get; set; }
    }
}
