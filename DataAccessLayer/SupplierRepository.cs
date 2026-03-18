using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DataAccessLayer
{
    public class SupplierRepository : BaseRepository<Supplier>
    {
        public override void Add(Supplier entity)
        {
            string query = "insert into Suppliers (SupplierID, SupplierName, PhoneNumber) values (@SupplierID, @SupplierName, @PhoneNumber)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SupplierID",entity.ID),
                new SqlParameter("@SupplierName",entity.CompanyName),
                new SqlParameter("@PhoneNumber",entity.PhoneNumber)
            };
            ExecuteNonQuery(query, parameters);
        }

        public override void Delete(Guid ID)
        {
            string query = "Delete from Suppliers where SupplierID=@SupplierID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SupplierID",ID)
            };
            ExecuteNonQuery(query, parameters);
        }

        public override List<Supplier> GetAll()
        {
            List<Supplier> suppliers = new List<Supplier>();
            string query = "select SupplierID, SupplierName, PhoneNumber from Suppliers";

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
                            suppliers.Add(new Supplier
                            {
                                ID = reader.GetGuid(0),
                                CompanyName = reader.GetString(1),
                                PhoneNumber = reader.GetString(2)
                            });
                        }
                    }
                }
            }

            return suppliers;
        }

        public override Supplier GetByID(Guid ID)
        {
            string query = "select SupplierID, SupplierName, PhoneNumber from Suppliers where SupplierID=@ID";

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
                            Supplier supplier = new Supplier
                            {
                                ID = reader.GetGuid(0),
                                CompanyName = reader.GetString(1),
                                PhoneNumber = reader.GetString(2)
                            };

                            return supplier;
                        }
                    }
                }
            }
            return null;
        }

        public override void Update(Supplier entity)
        {
            string query = "update Suppliers set SupplierName=@SupplierName, PhoneNumber=@PhoneNumber where SupplierID=@SupplierID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SupplierName",entity.CompanyName),
                new SqlParameter("@PhoneNumber",entity.PhoneNumber),
                new SqlParameter("@SupplierID",entity.ID)
            };
            ExecuteNonQuery(query, parameters);
        }
    }
}
