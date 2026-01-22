using SmartAcademyManagementSystem;
using System.Collections.Generic;
using System;

class Enrollments
{
    public int Id { get; set; }  // changed from EnrollmentId

    public Student Student { get; set; }
    public Courses Course { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public string PaymentMethod { get; set; }
    public bool IsPaid { get; set; }

    public Dictionary<Assessments, int?> Grades { get; set; } = new Dictionary<Assessments, int?>();

    public Enrollments(Student student, Courses course, string paymentMethod)
    {
        Student = student;
        Course = course;
        PaymentMethod = paymentMethod;
        EnrollmentDate = DateTime.Now;
        IsPaid = true;
    }

    public Enrollments(Student student, Courses course, DateTime enrollmentDate, bool isPaid, int id = 0, string paymentMethod = "LoadedFromDB")
    {
        Student = student;
        Course = course;
        EnrollmentDate = enrollmentDate;
        IsPaid = isPaid;
        Id = id; // assign here
        PaymentMethod = paymentMethod;
    }
}
