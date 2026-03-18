using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DataAccessLayer
{
    public abstract class BaseRepository<T> where T : BaseEntity
    {
        protected void ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection con = DbConnectionHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query,con))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public abstract List<T> GetAll();
        public abstract T GetByID(Guid ID);
        public abstract void Add(T entity);
        public abstract void Update(T entity);
        public abstract void Delete(Guid ID);
    }
}
