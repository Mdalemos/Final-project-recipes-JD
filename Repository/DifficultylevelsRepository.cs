using Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class DifficultylevelsRepository
    {
        private string _connectionString; //*

        public List<Difficultylevels> _CategoryList;
        public DifficultylevelsRepository()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();


        }
        public List<Difficultylevels> GetDifficultylevelsList()
        {
            List<Difficultylevels> Difficultylevels = new List<Difficultylevels>();
            string query = "SELECT DifficultyID, Levels FROM Difficultylevels";

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Difficultylevels.Add(new Difficultylevels
                            {
                                DifficultyID = reader.GetInt32(0),
                                Levels = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Error on SQL: {sqlEx.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro: {ex.Message}");
            }

            return Difficultylevels;
        }

        public void Insert(string Levels)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO Difficultylevels (Levels) 
                             VALUES (@Levels)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        
                        cmd.Parameters.Add("@Levels", SqlDbType.NVarChar).Value = Levels;
                        con.Open();
                        cmd.ExecuteNonQuery();


                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
        public Difficultylevels GetByLevels(string Levels)
        {
            Difficultylevels difficultylevels = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Difficultylevels WHERE Levels COLLATE Latin1_General_CI_AS = @Levels";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Levels", Levels);


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            difficultylevels = new Difficultylevels
                            {

                                Levels = reader["Levels"].ToString(),


                            };
                        }
                    }
                }
            }

            return difficultylevels;
        }
    }
}
