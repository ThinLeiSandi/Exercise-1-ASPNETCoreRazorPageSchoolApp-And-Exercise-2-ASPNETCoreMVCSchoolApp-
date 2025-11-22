using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SchoolAppCoreMVC.Models
{
    public class Instructor
    {
        [Key]
        public int InstructorID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime HireDate { get; set; }
    }
}