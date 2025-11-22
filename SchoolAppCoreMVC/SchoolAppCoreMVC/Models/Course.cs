using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SchoolAppCoreMVC.Models
{
    public class Course
    {
        public int CourseID { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }

        // Foreign Key
        public int DepartmentID { get; set; }

        public Department Department { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}