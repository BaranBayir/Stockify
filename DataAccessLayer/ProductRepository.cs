using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DataAccessLayer
{
    public class ProductRepository : BaseRepository<Product>
    {
        public override void Add(Product entity)
        {
            string query = @"insert into Products 
                    (ProductID, ProductName, CategoryID, SupplierID, Price, StockQuantity)
                    values 
                    (@ProductID, @ProductName, @CategoryID, @SupplierID, @Price, @StockQuantity)";
            
            SqlParameter[] parameters =
            {
                new SqlParameter("@ProductID",entity.ID),
                new SqlParameter("@ProductName",entity.Name),
                new SqlParameter("@CategoryID",entity.CategoryID),
                new SqlParameter("@SupplierID",entity.SupplierID),
                new SqlParameter("@Price",entity.Price),
                new SqlParameter("@StockQuantity",entity.StockQuantity)
            };
            ExecuteNonQuery(query, parameters);
        }

        public override void Delete(Guid ID)
        {
            string query = "delete from Products where ProductID=@ProductID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@ProductID",ID)
            };
            ExecuteNonQuery(query, parameters);
        }

        public override List<Product> GetAll()
        {
            List<Product> products = new List<Product>();
            string query = @"select P.ProductID, P.ProductName, P.Price, P.StockQuantity, C.CategoryName, C.CategoryID, S.SupplierName,S.SupplierID 
                            from Products as P inner join Categories as C on P.CategoryID=C.CategoryID
                            inner join Suppliers as S on P.SupplierID=S.SupplierID";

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
                            products.Add(new Product
                            {
                                ID = reader.GetGuid(0),
                                Name = reader.GetString(1),
                                Price = reader.GetDecimal(2),
                                StockQuantity = reader.GetInt32(3),
                                CategoryName = reader.GetString(4),
                                CategoryID = reader.GetGuid(5),
                                SupplierName = reader.GetString(6),
                                SupplierID = reader.GetGuid(7)
                            });
                        }
                    }
                }
            }
            return products;
        }

        public override Product GetByID(Guid ID)
        {
            string query = @"select P.ProductID, P.ProductName, P.Price, P.StockQuantity, C.CategoryName, C.CategoryID, S.SupplierName,S.SupplierID 
                            from Products as P inner join Categories as C on P.CategoryID=C.CategoryID
                            inner join Suppliers as S on P.SupplierID=S.SupplierID";
            using (SqlConnection con = DbConnectionHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query,con))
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
                            Product product = new Product
                            {
                                ID = reader.GetGuid(0),
                                Name = reader.GetString(1),
                                Price = reader.GetDecimal(2),
                                StockQuantity = reader.GetInt32(3),
                                CategoryName = reader.GetString(4),
                                CategoryID = reader.GetGuid(5),
                                SupplierName = reader.GetString(6),
                                SupplierID = reader.GetGuid(7)
                            };

                            return product;
                        }
                    }
                }
            }
            return null;
        }

        public override void Update(Product entity)
        {
            string query = @"update Products set ProductName=@ProductName, Price=@Price, StockQuantity=@StockQuantity
                            where ProductID=@ProductID";

            SqlParameter[] parameters =
            {
                new SqlParameter("@ProductName",entity.Name),
                new SqlParameter("@Price",entity.Price),
                new SqlParameter("@StockQuantity",entity.StockQuantity),
                new SqlParameter("@ProductID", entity.ID)
            };
            ExecuteNonQuery(query, parameters);
        }
    }
}
