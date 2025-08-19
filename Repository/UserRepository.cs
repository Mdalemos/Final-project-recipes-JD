using System.Data.SqlClient;
using System.Data;
using Models;

namespace Repository
{
    public class UserRepository
    {
        private string _connectionString; //*

        public UserRepository()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();
        }
        public bool GET(string UserLogin, string Password)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {

                string query = @"SELECT * FROM Users WHERE UserLogin = @Userlogin AND Password= @Password   AND activeaccount = 1";

                using (SqlCommand cmd = new SqlCommand(query, con))
                { 

                    cmd.Parameters.Add("@UserLogin", SqlDbType.NVarChar).Value = UserLogin;
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = Password;
                    con.Open();


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        return reader.Read();
                    }




                }
            }

        }
        public void Insert(User user1)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO Users (FirstName, LastName, Email, UserLogin, Password, ISadm, activeaccount) 
                                      VALUES (@FirstName, @LastName, @Email, @UserLogin, @Password, @ISadm, 1)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        
                        cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar).Value = user1.FirstName;
                        cmd.Parameters.Add("@LastName", SqlDbType.NVarChar).Value = user1.LastName;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = user1.Email;
                        cmd.Parameters.Add("@UserLogin", SqlDbType.NVarChar).Value = user1.UserLogin;
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = user1.Password;
                        cmd.Parameters.Add("@ISadm", SqlDbType.Bit).Value = user1.ISadm;

                        
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        Console.WriteLine($"{rowsAffected} linha(s) inserida(s).");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
            //comentário: o isadm e o activeaccount no regitro sempre terao valores fixos até serem alterados pelo adm.
            //Neste caso, o isadm como não preenchido assume automaticamente valor de 0 (false), ja o acctive account, como 
            //necessita de ser 1 (true) teve que ser atribuido na query com valor fixo.
        }
        public int GetUserId(string username, string password)
        {
            
            string query = "SELECT UserID FROM [Users] WHERE userLogin = @UserLogin AND Password = @Password";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);

                
                cmd.Parameters.AddWithValue("@UserLogin", username);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();
                var result = cmd.ExecuteScalar(); 

                
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            var query = "SELECT UserID, FirstName, Email, activeaccount FROM Users";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            UserID = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            Email = reader.GetString(2),
                            activeaccount = reader.GetBoolean(3)
                        });
                    }
                }
            }

            return users;
        }
        public void ToggleUserStatus(int userID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "UPDATE Users SET activeaccount = ~activeaccount WHERE UserID= @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public bool UpdatePersonalArea(User user)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"UPDATE Users 
                           SET FirstName = @FirstName, LastName = @LastName, UserLogin = @UserLogin, Email = @Email, Password = @Password 
                           WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", user.UserID);
                    cmd.Parameters.AddWithValue("@UserLogin", user.UserLogin);
                    cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", user.LastName);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;

                }
            }

        }
        public User GetUserById(int userId)
        {
            User user = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = "SELECT FirstName, LastName, Email, UserLogin, Password FROM Users WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                UserID = userId,
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Email = reader["Email"].ToString(),
                                UserLogin = reader["UserLogin"].ToString(),
                                Password = reader["Password"].ToString()
                            };
                        }
                    }
                }
            }

            return user;
        }
        public bool IsUserAdm(int userID)
        {
            bool Isadm = false;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"SELECT Isadm FROM Users WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        Isadm = Convert.ToBoolean(result);
                    }

                }
            }
            return Isadm;

        }
        public bool UserLoginExists(string userLogin)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE UserLogin = @UserLogin";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserLogin", userLogin);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public bool EmailExists(string email)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }

    }


