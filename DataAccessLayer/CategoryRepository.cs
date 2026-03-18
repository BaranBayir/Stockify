using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DataAccessLayer
{
    public class CategoryRepository : BaseRepository<Category>
    {
        public override void Add(Category entity)
        {
            string query = "insert into Categories (CategoryID,CategoryName) values (@CategoryID,@CategoryName)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@CategoryID",entity.ID),
                new SqlParameter("@CategoryName", entity.CategoryName)
            };
            ExecuteNonQuery(query, parameters);
        }

        public override void Delete(Guid ID)
        {
            string query = "Delete from Categories where CategoryID=@CategoryID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@CategoryID",ID)
            };
            ExecuteNonQuery(query, parameters);
        }

        public override List<Category> GetAll()
        {
            List<Category> categories = new List<Category>();
            string query = "select CategoryID, CategoryName from Categories";

            using (SqlConnection con = DbConnectionHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query,con))
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new Category
                            {
                                ID = reader.GetGuid(0),
                                CategoryName = reader.GetString(1)
                            });
                        }
                    }
                }
            }

            return categories;
        }

        public override Category GetByID(Guid ID)
        {
            string query = "select CategoryID, CategoryName from Categories where CategoryID=@ID";
            using (SqlConnection con = DbConnectionHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", ID);

                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Category category = new Category
                            {
                                ID = reader.GetGuid(0),
                                CategoryName = reader.GetString(1)
                            };

                            return category;
                        }
                    }
                }
            }
            return null;
        }

        public override void Update(Category entity)
        {
            string query = "Update Categories set CategoryName=@CategoryName where CategoryID=@ID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@CategoryName",entity.CategoryName),
                new SqlParameter("@ID",entity.ID)
            };
            ExecuteNonQuery(query, parameters);
        }
    }
}
