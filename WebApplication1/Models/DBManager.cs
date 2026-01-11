using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using WebApplication1.Models;


namespace WebApplication1.Models
{
    public class DBmanager
    {
        //private readonly string connStr = "Server=tcp:shinodb.database.windows.net,1433;" +
        //    "Initial Catalog=WebApplication1_db;" +
        //    "Persist Security Info=False;" +
        //    "User ID=shino;" +
        //    "Password=$rex990303;" +
        //    "MultipleActiveResultSets=False;" +
        //   "Encrypt=True;" +
        //    "TrustServerCertificate=False;Connection Timeout=30;";
       private readonly string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Database=Orders;User ID=shino;Password=123456;Trusted_Connection=True";
        //取得全部客戶資料
        public List<Customer> getCustomers()
        {
            List<Customer> customers = new List<Customer>();

            SqlConnection sqlConnection = new SqlConnection(connStr);
            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM Customers");
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();

            SqlDataReader reader = sqlCommand.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Customer customer = new Customer
                    {
                        CustomersID = reader.GetString(reader.GetOrdinal("CustomersID")), 
                        CustomersPass = reader.GetString(reader.GetOrdinal("CustomersPass")), 
                        CustomersName = reader.GetString(reader.GetOrdinal("CustomersName")), 
                        Email = reader.GetString(reader.GetOrdinal("Email")), 
                        Phone = reader.GetString(reader.GetOrdinal("Phone")),
                        Address = reader.GetString(reader.GetOrdinal("Address")) 
                    };
                    customers.Add(customer);
                }
            }
            else
            {
                Console.WriteLine("資料庫為空！");
            }
            sqlConnection.Close();
            return customers;
        }
        //要記錄用戶名給session用
        public string getCustomerName(string customerId)
        {
            string customerName = null;
            string sql = "SELECT CustomersName FROM Customers WHERE CustomersID = @CustomersID";

            SqlConnection sqlConnection = new SqlConnection(connStr);
            SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@CustomersID", customerId);

            sqlConnection.Open();
            var reader = sqlCommand.ExecuteReader();

            if (reader.Read())
            {
                customerName = reader["CustomersName"].ToString(); // 抓取客戶名字
            }

            sqlConnection.Close();
            return customerName;

        }

        //新增客戶
        public void newCustermer(Customer user)
        {
            SqlConnection sqlconnection = new SqlConnection(connStr);
            SqlCommand sqlcommand = new SqlCommand(
                @"INSERT INTO Customers (CustomersID, CustomersPass, CustomersName, Email, Phone, Address)
                VALUES (@CustomersID, @CustomersPass, @CustomersName, @Email, @Phone, @Address)");
            sqlcommand.Connection = sqlconnection;

            sqlcommand.Parameters.Add(new SqlParameter("@CustomersID", user.CustomersID));
            sqlcommand.Parameters.Add(new SqlParameter("@CustomersPass", user.CustomersPass));
            sqlcommand.Parameters.Add(new SqlParameter("@CustomersName", user.CustomersName));
            sqlcommand.Parameters.Add(new SqlParameter("@Email", user.Email));
            sqlcommand.Parameters.Add(new SqlParameter("@Phone", user.Phone));
            sqlcommand.Parameters.Add(new SqlParameter("@Address", user.Address));

            sqlconnection.Open();
            sqlcommand.ExecuteNonQuery();
            sqlconnection.Close();
        }

        //認證帳號密碼
        public Customer ValidateCustomer(string CustomersID, string CustomersPass)
        {

            
            string sql = $"SELECT * FROM Customers WHERE CustomersID = '{CustomersID}' AND CustomersPass = '{CustomersPass}'";

            
            Customer foundCustomer = null;

            SqlConnection sqlConnection = new SqlConnection(connStr);
            SqlCommand sqlCommand = new SqlCommand(sql);
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();

            var reader = sqlCommand.ExecuteReader();

            if (reader.Read())
            {
                foundCustomer = new Customer
                {
                    CustomersID = reader["CustomersID"].ToString(),
                    CustomersPass = reader["CustomersPass"].ToString(),
                };
            }
            sqlConnection.Close();
            return foundCustomer;
        }

        //修改個人資料
        public void UpdateCustomer(Customer user)
        {
            SqlConnection sqlConnection = new SqlConnection(connStr);
            string query = @"
                            UPDATE Customers 
                            SET CustomersName = @CustomersName, 
                                Phone = @Phone, 
                                Address = @Address
                            WHERE CustomersID = @CustomersID";
            try
            {
                SqlCommand sqlCommand = new SqlCommand(query);
                sqlCommand.Connection = sqlConnection;

                sqlCommand.Parameters.AddWithValue("@CustomersID", user.CustomersID);
                sqlCommand.Parameters.AddWithValue("@CustomersName", user.CustomersName);
                sqlCommand.Parameters.AddWithValue("@Phone", user.Phone);
                sqlCommand.Parameters.AddWithValue("@Address", user.Address);

                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                
            }
            catch (Exception e)
            {
                throw;
            }
            finally
            {
                // 確保連線被正確關閉
                if (sqlConnection.State == System.Data.ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }

        //修改密碼
        public void UpdatePassword(string CustomersID, string NewPassword)
        {
            SqlConnection sqlConnection = new SqlConnection(connStr);
            string query = @"
                            UPDATE Customers 
                            SET CustomersPass = @NewPassword
                            WHERE CustomersID = @CustomersID";
            try
            {
                SqlCommand sqlCommand = new SqlCommand(query);
                sqlCommand.Connection = sqlConnection;
                sqlCommand.Parameters.AddWithValue("@CustomersID", CustomersID);
                sqlCommand.Parameters.AddWithValue("@NewPassword", NewPassword);
                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                throw;
            }
            finally
            {
                // 確保連線被正確關閉
                if (sqlConnection.State == System.Data.ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }

        //取得產品資料
        public List<Product> getProducts()
        {
            List<Product> products = new List<Product>();
            string query = @"SELECT p.ProductID,
                                    p.ProductName,
                                    p.Description,
                                    p.Price,
                                    p.StockQuantity,
                                    p.Category,
                                    p.ImageURL,
                                    cu.CustomersName AS CustomerName,
                                    p.CustomersID
                            FROM Products AS p
                            INNER JOIN Customers AS cu
                                ON p.CustomersID = cu.CustomersID";
            SqlConnection sqlConnection = new SqlConnection(connStr);
            SqlCommand sqlCommand = new SqlCommand(query);
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            SqlDataReader reader = sqlCommand.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Product product = new Product
                    {
                        ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")), 
                        ProductName = reader.GetString(reader.GetOrdinal("ProductName")), 
                        Description = reader.GetString(reader.GetOrdinal("Description")), 
                        Price = reader.GetDecimal(reader.GetOrdinal("Price")), 
                        Category = reader.GetString(reader.GetOrdinal("Category")),
                        StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
                        ImageURL = reader.GetString(reader.GetOrdinal("ImageURL")),
                        CustomersID = reader.GetString(reader.GetOrdinal("CustomersID")), // 取得 CustomerID
                        CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")) // 取得 CustomerName
                    };
                    products.Add(product);
                }
            }
            else
            {
                Console.WriteLine("資料庫為空！");
            }
            sqlConnection.Close();
            return products;
        }

        //上傳商品
        public void AddProduct(Product product)
        {
            string query = @"
        INSERT INTO Products (ProductName, Description, Price, StockQuantity, Category, ImageURL, CustomersID)
        VALUES (@ProductName, @Description, @Price, @StockQuantity, @Category, @ImageURL, @CustomersID)";

            SqlConnection sqlConnection = new SqlConnection(connStr);
            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);

            sqlCommand.Parameters.AddWithValue("@ProductName", product.ProductName);
            sqlCommand.Parameters.AddWithValue("@Description", product.Description ?? (object)DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@Price", product.Price);
            sqlCommand.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
            sqlCommand.Parameters.AddWithValue("@Category", product.Category);
            sqlCommand.Parameters.AddWithValue("@ImageURL", product.ImageURL ?? (object)DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@CustomersID", product.CustomersID);

            sqlConnection.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
        }
        //刪除單一產品
        public void DeleteProduct(int productId)
        {   
            SqlConnection sqlConnection = new SqlConnection(connStr);
            string query = "DELETE FROM Products WHERE ProductID = @ProductID";
            try 
            { 
                            
                SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.AddWithValue("@ProductID", productId);

                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                throw;
            }            
            finally
            {
                // 確保連線被正確關閉
                if (sqlConnection.State == System.Data.ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }

        }

        //修改商品
        public void UpdateProduct(Product product)
        {
            string query = @"UPDATE Products SET 
                     ProductName = @ProductName,
                     Description = @Description,
                     Price = @Price,
                     StockQuantity = @StockQuantity,
                     Category = @Category,
                     ImageURL = @ImageURL
                     WHERE ProductID = @ProductID";
            SqlConnection sqlConnection = new SqlConnection(connStr);
            try 
            {
                
            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            
            sqlCommand.Parameters.AddWithValue("@ProductName", product.ProductName);
            sqlCommand.Parameters.AddWithValue("@Description", product.Description ?? (object)DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@Price", product.Price);
            sqlCommand.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
            sqlCommand.Parameters.AddWithValue("@Category", product.Category);
            sqlCommand.Parameters.AddWithValue("@ImageURL", product.ImageURL ?? (object)DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@ProductID", product.ProductID);

            sqlConnection.Open();
            sqlCommand.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                throw;
            }
            finally
            {
                if (sqlConnection.State == System.Data.ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }

        //創建訂單
        public int CreateOrder(Order order)
        {
            int newOrderId = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // 注意 [Order] 如果是保留字，就用中括號包住
                // 透過 OUTPUT INSERTED.OrderID 拿到自增的主鍵
                string query = @"
                INSERT INTO [Order] (CustomerID, OrderDate, ShippingAddress)
                OUTPUT INSERTED.OrderID
                VALUES (@CustomerID, @OrderDate, @ShippingAddress);
            ";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", order.CustomerID);
                    cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                    cmd.Parameters.AddWithValue("@ShippingAddress", order.ShippingAddress ?? (object)DBNull.Value);

                    // ExecuteScalar() 可以抓到 OUTPUT INSERTED.OrderID 的回傳值
                    newOrderId = (int)cmd.ExecuteScalar();
                }
            }

            return newOrderId;
        }

        //訂單明細
        public void CreateOrderDetail(OrderDetail detail)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // Insert Into OrderDetail
                string query = @"
                INSERT INTO OrderDetail (OrderID, ProductID, Quantity, TotalAmount)
                VALUES (@OrderID, @ProductID, @Quantity, @TotalAmount);
            ";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", detail.OrderID);
                    cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                    cmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                    cmd.Parameters.AddWithValue("@TotalAmount", detail.TotalAmount);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        //查詢訂單
        public List<Order> GetOrdersByCustomerID(string customerID)
        {
            List<Order> orders = new List<Order>();

            string query = @"SELECT * FROM [Order] WHERE CustomerID = @CustomerID ORDER BY OrderDate DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Order order = new Order
                    {
                        OrderID = reader.GetInt32(reader.GetOrdinal("OrderID")),
                        CustomerID = reader.GetString(reader.GetOrdinal("CustomerID")),
                        OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                        ShippingAddress = reader.GetString(reader.GetOrdinal("ShippingAddress"))
                    };
                    orders.Add(order);
                }
            }
            return orders;
        }
        //查詢訂單明細
        public List<OrderDetail> GetOrderDetailsByOrderID(int orderID)
        {
            List<OrderDetail> details = new List<OrderDetail>();

            string query = @"
                            SELECT od.OrderDetailID, od.OrderID, od.ProductID, od.Quantity, od.TotalAmount,
                                   p.ProductName, p.Category, p.Price, p.CustomersID AS SellerID,
                                   c.CustomersName AS SellerName, c.Email AS SellerEmail
                            FROM OrderDetail od
                            INNER JOIN Products p ON od.ProductID = p.ProductID
                            INNER JOIN Customers c ON p.CustomersID = c.CustomersID
                            WHERE od.OrderID = @OrderID";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    OrderDetail detail = new OrderDetail
                    {
                        OrderDetailID = reader.GetInt32(reader.GetOrdinal("OrderDetailID")),
                        OrderID = reader.GetInt32(reader.GetOrdinal("OrderID")),
                        ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                        Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                        TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),

                        // 商品資訊
                        ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                        Category = reader.GetString(reader.GetOrdinal("Category")),
                        Price = reader.GetDecimal(reader.GetOrdinal("Price")),

                        // 賣家資訊
                        SellerID = reader.GetString(reader.GetOrdinal("SellerID")),
                        SellerName = reader.GetString(reader.GetOrdinal("SellerName")),
                        SellerEmail = reader.GetString(reader.GetOrdinal("SellerEmail"))
                    };

                    details.Add(detail);
                }
            }
            return details;
        }
        //查詢誰買了我的商品
        public List<BuyerOfMyProduct> GetBuyersOfMyProducts(string sellerID)
        {
            List<BuyerOfMyProduct> result = new List<BuyerOfMyProduct>();
            string query = @"
                            SELECT 
                                p.ProductName,
                                p.Price,
                                od.Quantity,
                                o.OrderDate,
                                buyer.CustomersID   AS BuyerID,
                                buyer.CustomersName AS BuyerName,
                                buyer.Address       AS BuyerAddress,
                                buyer.Email         AS BuyerEmail
                            FROM Products p
                            INNER JOIN OrderDetail od ON p.ProductID = od.ProductID
                            INNER JOIN [Order] o      ON od.OrderID = o.OrderID
                            INNER JOIN Customers buyer ON o.CustomerID = buyer.CustomersID
                            WHERE p.CustomersID = @SellerID
                            ORDER BY o.OrderDate DESC
                            ";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SellerID", sellerID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    BuyerOfMyProduct item = new BuyerOfMyProduct();
                    // 商品相關
                    item.ProductName = reader["ProductName"].ToString();
                    item.Price = reader.GetDecimal(reader.GetOrdinal("Price"));
                    item.Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"));
                    item.OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"));
                    // 買家相關
                    item.BuyerID = reader["BuyerID"].ToString();
                    item.BuyerName = reader["BuyerName"].ToString();
                    item.BuyerAddress = reader["BuyerAddress"].ToString();
                    item.BuyerEmail = reader["BuyerEmail"].ToString();
                    result.Add(item);
                }
            }
            return result;
        }

    }
}


