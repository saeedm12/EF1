using EntityFramework1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework1.Contexts
{
    public class ItiDbContext:DbContext
    {
        public ItiDbContext():base()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ItiDB;Trusted_Connection=true;TrustServerCertificate=true");
        }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Stud_Course> stud_Courses { get; set; }
        public DbSet<Department>Departments  { get; set; }
        public DbSet<Instructor> instructors { get; set; }
        public DbSet<Topic> topics { get; set; }
        public DbSet<Course_Inst> course_Insts { get; set; }

    }
}
