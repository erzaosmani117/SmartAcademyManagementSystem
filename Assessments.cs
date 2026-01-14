using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartAcademyManagementSystem
{
    class Assessments
    {
        public Courses Course { get; set; }      // The course this assessment belongs to
        public string Title { get; set; }        // Name of the assessment
        public int MaxScore { get; set; }        // Maximum possible score
        public DateTime DueDate { get; set; }    // Optional: due date

        public Assessments(Courses course, string title, int maxScore, DateTime dueDate)
        {
            Course = course;
            Title = title;
            MaxScore = maxScore;
            DueDate = dueDate;
        }

        public void ShowDetails()
        {
            Console.WriteLine($"{Title} - Max Score: {MaxScore} - Course: {Course.Title} - Due: {DueDate.ToShortDateString()}");
        }

    }
}
