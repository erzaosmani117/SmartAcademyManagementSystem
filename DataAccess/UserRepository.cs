using System;
using System.Collections.Generic;
using Npgsql;
using SmartAcademyManagementSystem;

namespace SmartAcademyManagementSystem.DataAccess
{
    class UserRepository
    {
        // Get all users from DB
        public List<Users> GetAllUsers()
        {
            List<Users> users = new List<Users>();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Users";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            try
                            {
                                string role = reader["role"].ToString().ToLower();
                                Users user = null;

                                if (role == "student")
                                {
                                    user = new Student(
                                        Convert.ToInt32(reader["id"]),
                                        reader["first_name"].ToString(),
                                        reader["last_name"].ToString(),
                                        reader["email"].ToString(),
                                        reader["password"].ToString(),
                                        null, // Address will be loaded separately if needed
                                        null, // BirthDate nullable
                                        DateTime.Now
                                    );
                                }
                                else if (role == "instructor")
                                {
                                    user = new Instructors(
                                        Convert.ToInt32(reader["id"]),
                                        reader["first_name"].ToString(),
                                        reader["last_name"].ToString(),
                                        reader["email"].ToString(),
                                        reader["password"].ToString(),
                                        null,
                                        DateTime.Now,
                                        "",
                                        0m
                                    );
                                }
                                else if (role == "admin")
                                {
                                    user = new Admin(
                                        Convert.ToInt32(reader["id"]),
                                        reader["first_name"].ToString(),
                                        reader["last_name"].ToString(),
                                        reader["email"].ToString(),
                                        reader["password"].ToString()
                                    );
                                }

                                if (user != null)
                                    users.Add(user);
                            }
                            catch (Exception exUser)
                            {
                                Console.WriteLine($"Error reading user from DB: {exUser.Message}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database or fetching users: {ex.Message}");
            }

            return users;
        }

        // Add a user to DB
        public void AddUser(Users user)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    int userId;

                    try
                    {
                        string userQuery = @"INSERT INTO Users
                                             (first_name, last_name, gender, email, password, phone_number, role)
                                             VALUES (@first_name,@last_name,@gender,@email,@password,@phone_number,@role)
                                             RETURNING id;";

                        using (var cmd = new NpgsqlCommand(userQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("first_name", user.FirstName);
                            cmd.Parameters.AddWithValue("last_name", user.LastName);
                            cmd.Parameters.AddWithValue("gender", user is Student ? "F" : "M");
                            cmd.Parameters.AddWithValue("email", user.Email);
                            cmd.Parameters.AddWithValue("password", user.GetHashedPassword());
                            cmd.Parameters.AddWithValue("phone_number", "+111000000");
                            cmd.Parameters.AddWithValue("role", user.Role.ToLower());

                            userId = (int)cmd.ExecuteScalar();
                        }
                    }
                    catch (Exception exInsert)
                    {
                        Console.WriteLine($"Error inserting user: {exInsert.Message}");
                        return;
                    }

                    // Insert specialized tables
                    try
                    {
                        if (user.Role.ToLower() == "student")
                        {
                            Student s = user as Student;
                            string studentQuery = @"INSERT INTO Students
                                                    (id, address, birth_date, enrollment_date, status)
                                                    VALUES (@id, @address, @birth_date, @enrollment_date, @status);";

                            using (var cmd = new NpgsqlCommand(studentQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("id", userId);
                                cmd.Parameters.AddWithValue("address", s.Address ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("birth_date", s.BirthDate.HasValue ? (object)s.BirthDate.Value : DBNull.Value);
                                cmd.Parameters.AddWithValue("enrollment_date", s.EnrollmentDate);
                                cmd.Parameters.AddWithValue("status", s.Status ?? "active");
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (user.Role.ToLower() == "instructor")
                        {
                            Instructors i = user as Instructors;
                            string instrQuery = @"INSERT INTO Instructors
                                                  (id, address, hire_date, specialization, salary)
                                                  VALUES (@id, @address, @hire_date, @specialization, @salary);";

                            using (var cmd = new NpgsqlCommand(instrQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("id", userId);
                                cmd.Parameters.AddWithValue("address", i.Address ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("hire_date", i.HireDate);
                                cmd.Parameters.AddWithValue("specialization", i.Specialization);
                                cmd.Parameters.AddWithValue("salary", i.Salary);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        // Admins do not need a separate table
                    }
                    catch (Exception exSpecial)
                    {
                        Console.WriteLine($"Error inserting specialized user data: {exSpecial.Message}");
                    }
                }
            }
            catch (Exception exConn)
            {
                Console.WriteLine($"Database connection error: {exConn.Message}");
            }
        }

        // Get user by email & password
        public Users GetUserByEmailPassword(string email, string password)
        {
            Users user = null;

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Users WHERE email=@email";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("email", email);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                try
                                {
                                    string role = reader["role"].ToString().ToLower();
                                    string dbHashedPassword = reader["password"].ToString();

                                    // Verify password using static method
                                    if (!Users.VerifyPasswordStatic(password, dbHashedPassword))
                                        return null;

                                    if (role == "student")
                                    {
                                        user = new Student(
                                            Convert.ToInt32(reader["id"]),
                                            reader["first_name"].ToString(),
                                            reader["last_name"].ToString(),
                                            reader["email"].ToString(),
                                            dbHashedPassword,
                                            null,
                                            null,
                                            DateTime.Now
                                        );
                                    }
                                    else if (role == "instructor")
                                    {
                                        user = new Instructors(
                                            Convert.ToInt32(reader["id"]),
                                            reader["first_name"].ToString(),
                                            reader["last_name"].ToString(),
                                            reader["email"].ToString(),
                                            dbHashedPassword,
                                            null,
                                            DateTime.Now,
                                            "",
                                            0m
                                        );
                                    }
                                    else if (role == "admin")
                                    {
                                        user = new Admin(
                                            Convert.ToInt32(reader["id"]),
                                            reader["first_name"].ToString(),
                                            reader["last_name"].ToString(),
                                            reader["email"].ToString(),
                                            dbHashedPassword
                                        );
                                    }
                                }
                                catch (Exception exUser)
                                {
                                    Console.WriteLine($"Error creating user object: {exUser.Message}");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching user from DB: {ex.Message}");
            }

            return user;
        }
    }
}
