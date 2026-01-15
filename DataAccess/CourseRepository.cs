using Npgsql;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem.DataAccess
{
    class CourseRepository
    {
        // Get all courses from database
        public List<Courses> GetAllCourses()
        {
            List<Courses> courses = new List<Courses>();

            string query = "SELECT id, course_name, price FROM Courses";

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        courses.Add(new Courses(
                            Convert.ToInt32(reader["id"]),
                            reader["course_name"].ToString(),
                            Convert.ToDecimal(reader["price"])
                        ));
                    }
                }
            }

            return courses;
        }

        // Get a single course by ID
        public Courses GetCourseById(int id)
        {
            Courses course = null;
            string query = "SELECT id, course_name, price FROM Courses WHERE id = @id";

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            course = new Courses(
                                Convert.ToInt32(reader["id"]),
                                reader["course_name"].ToString(),
                                Convert.ToDecimal(reader["price"])
                            );
                        }
                    }
                }
            }

            return course;
        }

        // Add a new course to the database
        public void AddCourse(string title, decimal price)
        {
            string query = @"INSERT INTO Courses
                     (course_name, price, description, category, level, duration, max_students)
                     VALUES (@title, @price, @desc, @category, @level, @duration, @maxStudents);";

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("title", title);
                    cmd.Parameters.AddWithValue("price", price);
                    cmd.Parameters.AddWithValue("desc", $"This is a comprehensive course on {title}, designed to help students learn the fundamentals and advance their skills."); // placeholder
                    cmd.Parameters.AddWithValue("category", "General");          // placeholder
                    cmd.Parameters.AddWithValue("level", "beginner");           // placeholder
                    cmd.Parameters.AddWithValue("duration", 1);                 // placeholder
                    cmd.Parameters.AddWithValue("maxStudents", 30);             // placeholder

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
