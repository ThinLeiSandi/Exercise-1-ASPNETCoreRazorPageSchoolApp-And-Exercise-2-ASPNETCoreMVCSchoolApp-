namespace SchoolAppCore.Models;

public partial class Course
{
    public int CourseID { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Credits { get; set; }

    public int DepartmentID { get; set; }

    public virtual Department? Department { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
