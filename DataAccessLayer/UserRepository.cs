using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DataAccessLayer
{
    public class UserRepository : BaseRepository<User>
    {
        public User Login(string username, string hashpassword)
        {
            string query = "select UserID, Username, PasswordHash from Users where Username=@username and PasswordHash=@passwordhash";
            using (SqlConnection con = DbConnectionHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@passwordhash", hashpassword);

                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                ID = reader.GetGuid(0),
                                Username = reader.GetString(1),
                                PasswordHash = reader.GetString(2)
                            };
                        }
                    }
                }
            }

            return null;
        }
        public override void Add(User entity)
        {
            string query = "insert into Users (UserID, Username, PasswordHash) values (@ID, @User, @Pass)";
            SqlParameter[] parameters = {
            new SqlParameter("@ID", entity.ID),
            new SqlParameter("@User", entity.Username),
            new SqlParameter("@Pass", entity.PasswordHash)
        };
            ExecuteNonQuery(query, parameters);
        }

        public override void Delete(Guid ID)
        {
            string query = "delete from Users where UserID=@UserID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@UserID",ID)
            };
            ExecuteNonQuery(query, parameters);
        }

        public override List<User> GetAll()
        {
            List<User> users = new List<User>();
            string query = "select UserID, Username, PasswordHash from Users";

            using (SqlConnection con = DbConnectionHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                ID = reader.GetGuid(0),
                                Username = reader.GetString(1),
                                PasswordHash = reader.GetString(2)
                            });
                        }
                    }
                }
            }

            return users;
        }

        public override User GetByID(Guid ID)
        {
            string query = "select UserID, Username, PasswordHash from Users where UserID=@ID";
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
                            User user = new User
                            {
                                ID = reader.GetGuid(0),
                                Username = reader.GetString(1),
                                PasswordHash = reader.GetString(2)
                            };

                            return user;
                        }
                    }
                }
            }
            return null;
        }

        public override void Update(User entity)
        {
            string query = @"update Users set Username=@Username, PasswordHash=@PasswordHash 
                            where UserID=@UserID";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Username",entity.Username),
                new SqlParameter("@PasswordHash",entity.PasswordHash),
                new SqlParameter("@UserID",entity.ID)
            };
            ExecuteNonQuery(query, parameters);
        }
    }
}
