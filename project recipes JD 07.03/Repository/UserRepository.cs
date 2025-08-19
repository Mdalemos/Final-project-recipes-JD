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

                string query = @"SELECT * FROM Users WHERE UserLogin = @Userlogin AND Password= @Password ";

                using (SqlCommand cmd = new SqlCommand(query, con))
                { //add os parametros para consulta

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
                    string query = @"INSERT INTO Users (FirstName, LastName, Email, UserLogin, Password, ISadm) 
                             VALUES (@FirstName, @LastName, @Email, @UserLogin, @Password, @ISadm)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Adiciona os parâmetros com os valores do objeto 'user'
                        cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar).Value = user1.FirstName;
                        cmd.Parameters.Add("@LastName", SqlDbType.NVarChar).Value = user1.LastName;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = user1.Email;
                        cmd.Parameters.Add("@UserLogin", SqlDbType.NVarChar).Value = user1.UserLogin;
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = user1.Password;
                        cmd.Parameters.Add("@ISadm", SqlDbType.Bit).Value = user1.ISadm;

                        // Abre a conexão e executa o comando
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
        }
    }

}
