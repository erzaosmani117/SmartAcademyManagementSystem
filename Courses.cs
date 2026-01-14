using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartAcademyManagementSystem
{
    class Courses
    {
        //represent ONE course with id, title, and price
        public int CourseId { get; private set; }
        public string Title { get; private set; }
        public decimal Price { get; private set; }

        public Courses(int id, string title, decimal price)
        {
            CourseId = id;
            Title = title;
            Price = price;
        }

        public void ShowDetails()
        {
            Console.WriteLine($"{CourseId}. {Title} - €{Price}");
        }
    }
}
