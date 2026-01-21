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

            try
            {
                string query = "SELECT id, course_name, price FROM Courses";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            try
                            {
                                courses.Add(new Courses(
                                    Convert.ToInt32(reader["id"]),
                                    reader["course_name"].ToString(),
                                    Convert.ToDecimal(reader["price"])
                                ));
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error reading course data: {ex.Message}");
                            }
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine($"Database error while fetching courses: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching courses: {ex.Message}");
            }

            return courses;
        }

        // Get a single course by ID
        public Courses GetCourseById(int id)
        {
            Courses course = null;

            try
            {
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
                                try
                                {
                                    course = new Courses(
                                        Convert.ToInt32(reader["id"]),
                                        reader["course_name"].ToString(),
                                        Convert.ToDecimal(reader["price"])
                                    );
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Error reading course data: {ex.Message}");
                                }
                            }
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine($"Database error while fetching course by ID: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching course by ID: {ex.Message}");
            }

            return course;
        }

        // Add a new course to the database
        public void AddCourse(string title, decimal price)
        {
            try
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
                        cmd.Parameters.AddWithValue("desc", $"This is a comprehensive course on {title}, designed to help students learn the fundamentals and advance their skills.");
                        cmd.Parameters.AddWithValue("category", "General");
                        cmd.Parameters.AddWithValue("level", "beginner");
                        cmd.Parameters.AddWithValue("duration", 1);
                        cmd.Parameters.AddWithValue("maxStudents", 30);

                        cmd.ExecuteNonQuery();
                    }
                }

                Console.WriteLine($"Course '{title}' added successfully.");
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine($"Database error while adding course: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while adding course: {ex.Message}");
            }
        }
    }
}
