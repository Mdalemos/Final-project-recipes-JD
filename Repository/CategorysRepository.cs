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
    public class CategorysRepository
    {
        private string _connectionString; //*

        public List<Categorys> _CategoryList;
        public CategorysRepository()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();


        }
        public List<Categorys> GetCategoryList()
        {
            List<Categorys> category = new List<Categorys>();
            string query = "SELECT CategoryID, Description FROM Categorys";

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
                            category.Add(new Categorys
                            {
                                CategoryId = reader.GetInt32(0),
                                Description = reader.GetString(1)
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

            return category;
        }
        public void Insert(string Description)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO Categorys (Description) 
                             VALUES (@Description)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        
                        cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = Description;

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
        public Categorys GetByCategory(string description)
        {
            Categorys categorys = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Categorys WHERE Description COLLATE Latin1_General_CI_AS = @Description";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Description", description);


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            categorys = new Categorys
                            {

                                Description = reader["Description"].ToString(),


                            };
                        }
                    }
                }
            }

            return categorys;
        }
    }
}

