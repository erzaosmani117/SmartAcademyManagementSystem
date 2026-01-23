using Npgsql;
using System;
using System.Collections.Generic;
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
                                //make user null at first so it does not point at any object yet, later bases on type it can be student, instructor, admin
                                Users user = null;

                                string password = reader["password"].ToString(); 

                                if (role == "student")
                                {
                                    user = new Student(
                                        Convert.ToInt32(reader["id"]),
                                        reader["first_name"].ToString(),
                                        reader["last_name"].ToString(),
                                        reader["email"].ToString(),
                                        password, 
                                        null, // load from Students table if needed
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
                                        password, 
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
                                        password 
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
                Console.WriteLine($"Error connecting to DB or fetching users: {ex.Message}");
            }
            return users;
        }

        // Add user to DB
        public void AddUser(Users user)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // Insert into Users table
                    string userQuery = @"INSERT INTO Users
                                         (first_name, last_name, gender, email, password, phone_number, role)
                                         VALUES (@first_name,@last_name,@gender,@email,@password,@phone_number,@role)
                                         RETURNING id;";

                    int userId;
                    using (var cmd = new NpgsqlCommand(userQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("first_name", user.FirstName);
                        cmd.Parameters.AddWithValue("last_name", user.LastName);
                        cmd.Parameters.AddWithValue("gender", user is Student ? "F" : "M");
                        cmd.Parameters.AddWithValue("email", user.Email);
                        cmd.Parameters.AddWithValue("password", user.Password); 
                        cmd.Parameters.AddWithValue("phone_number", "+111000000"); // placeholder
                        cmd.Parameters.AddWithValue("role", user.Role.ToLower());

                        userId = (int)cmd.ExecuteScalar();
                    }

                    // Insert into specialized tables
                    if (user.Role.ToLower() == "student")
                    {
                        //Student inherits from User
                        Student s = user as Student;
                        string studentQuery = @"INSERT INTO Students
                                                (id, address, birth_date, enrollment_date, status)
                                                VALUES (@id, @address, @birth_date, @enrollment_date, @status);";

                        using (var cmd = new NpgsqlCommand(studentQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("id", userId);
                            //if address is null, store NULL in database.
                            cmd.Parameters.AddWithValue("address", s.Address ?? (object)DBNull.Value);
                            //if birth date exists, store it; otherwise store NULL.
                            cmd.Parameters.AddWithValue("birth_date", s.BirthDate.HasValue ? (object)s.BirthDate.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("enrollment_date", s.EnrollmentDate);
                            //if status is null, default to "active"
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
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding user: {ex.Message}");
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
                                string role = reader["role"].ToString().ToLower();
                                string dbPassword = reader["password"].ToString(); // plain text

                                // Compare passwords directly
                                if (password != dbPassword)
                                    return null;

                                if (role == "student")
                                {
                                    user = new Student(
                                        Convert.ToInt32(reader["id"]),
                                        reader["first_name"].ToString(),
                                        reader["last_name"].ToString(),
                                        reader["email"].ToString(),
                                        dbPassword,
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
                                        dbPassword,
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
                                        dbPassword
                                    );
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

        public Users GetUserByEmail(string email)
        {
            try
            {
                string query = @"SELECT id, first_name, last_name, email, password, role
                                 FROM Users
                                 WHERE email = @Email;";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("Email", email);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string role = reader["role"].ToString();

                                // Build user object based on role
                                switch (role.ToLower())
                                {
                                    case "student":
                                        return new Student(
                                            Convert.ToInt32(reader["id"]),
                                            reader["first_name"].ToString(),
                                            reader["last_name"].ToString(),
                                            reader["email"].ToString(),
                                            reader["password"].ToString(),
                                            "", // address (optional)
                                            null, // birthDate
                                            DateTime.Now // enrollmentDate placeholder
                                        );

                                    case "instructor":
                                        return new Instructors(
                                            Convert.ToInt32(reader["id"]),
                                            reader["first_name"].ToString(),
                                            reader["last_name"].ToString(),
                                            reader["email"].ToString(),
                                            reader["password"].ToString(),
                                            "", // address placeholder
                                            DateTime.Now, // hireDate placeholder
                                            "", // specialization
                                            0 // salary placeholder
                                        );

                                    case "admin":
                                        return new Admin(
                                            Convert.ToInt32(reader["id"]),
                                            reader["first_name"].ToString(),
                                            reader["last_name"].ToString(),
                                            reader["email"].ToString(),
                                            reader["password"].ToString()
                                        );

                                    default:
                                        return null;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking email in DB: {ex.Message}");
            }

            return null;
        }


    }
}
