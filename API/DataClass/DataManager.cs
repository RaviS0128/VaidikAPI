using API.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace APIS.DataClass
{
    public class DataManager
    {
        DataConnection cnn = new DataConnection();
        #region App Data Logics

       

        public DataTable IsLogin(string username, string userpwd)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_IsLogin", cnn.con);
            cmd.Parameters.AddWithValue("@stusername", username);
            cmd.Parameters.AddWithValue("@strpassword", userpwd);       
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public string addwish(string username, int productid,string ip)
        {
            var cmd = new SqlCommand("Mob_AddWishlist", cnn.con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@productid", productid);
            cmd.Parameters.AddWithValue("@ip", ip);


            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
                return cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return ex.Message.ToString();
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable MasterOrderID()
        {

                Guid orderid = new Guid();
                Order_Master om = new Order_Master();
                om.OrderKeyStatus = "Active";
            //    DateTime insdt = DateTime.Now;
           om.InsertDate = DateTime.Now;
            var cmd = new SqlCommand("Mob_AddOrderMaster", cnn.con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OrderKeyStatus", "Active");
            cmd.Parameters.AddWithValue("@InsertDate", DateTime.Now);


            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
             cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                ex.Message.ToString();
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
            DataTable dt = new DataTable();
            var cmd1 = new SqlCommand("Mob_GetLastOrder", cnn.con);
            cmd1.CommandType = CommandType.StoredProcedure;
            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd1);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd1.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd1.Connection.State == ConnectionState.Open)
                    cmd1.Connection.Close();
                cmd1.Dispose();
                return dt;
            }
            finally
            {
                if (cmd1.Connection.State == ConnectionState.Open)
                    cmd1.Connection.Close();
                cmd1.Dispose();
                SqlConnection.ClearPool(cmd1.Connection);
            }

        }
        public DataTable CheckEntry(string orderGUID, int productid, string username)
        {

            DataTable dt = new DataTable();
            var cmd1 = new SqlCommand("Mob_CheckEntry", cnn.con);
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@orderid", orderGUID);
            cmd1.Parameters.AddWithValue("@productid", productid);        
            cmd1.Parameters.AddWithValue("@username", username);
          
            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd1);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd1.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd1.Connection.State == ConnectionState.Open)
                    cmd1.Connection.Close();
                cmd1.Dispose();
                return dt;
            }
            finally
            {
                if (cmd1.Connection.State == ConnectionState.Open)
                    cmd1.Connection.Close();
                cmd1.Dispose();
                SqlConnection.ClearPool(cmd1.Connection);
            }

        }
        public string addcart(string Id, int productid,decimal price,  int qty, int ProductSpecificationId,string username,string type)
        {
            var cmd = new SqlCommand("Mob_Addcartlist", cnn.con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@orderid", Id);
            cmd.Parameters.AddWithValue("@productid", productid);
            cmd.Parameters.AddWithValue("@price", price);          
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@ProductSpecificationId", ProductSpecificationId);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@type", type);


            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
                return cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return string.Empty;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public string addshipping(string orderGUID,string FirstName, string LastName, string Address, string Landmark, string City, string Pincode, string Contactnumber,string  UserName, decimal Delivery_Charge, string Delivery_Date, string Delivery_Slot)
        {
            var cmd = new SqlCommand("Mob_AddShipping", cnn.con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@orderGUID", orderGUID);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Landmark", Landmark);
            cmd.Parameters.AddWithValue("@City", City);
            cmd.Parameters.AddWithValue("@Pincode", Pincode);
            cmd.Parameters.AddWithValue("@Contactnumber", Contactnumber);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@Delivery_Charge", Delivery_Charge);
            cmd.Parameters.AddWithValue("@Delivery_Date", Delivery_Date);
            cmd.Parameters.AddWithValue("@Delivery_Slot", Delivery_Slot);


            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
                return cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return ex.Message.ToString();
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public string addprofile(string username, string address, string city, string state, string country, string pin,string contactno, string profilename,string email)
        {
            var cmd = new SqlCommand("Mob_AddEditProfile", cnn.con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@city", city);
            cmd.Parameters.AddWithValue("@state", state);
            cmd.Parameters.AddWithValue("@country", country);
            cmd.Parameters.AddWithValue("@pin", pin);
            cmd.Parameters.AddWithValue("@contactno", contactno);
            cmd.Parameters.AddWithValue("@profilename", profilename);
            cmd.Parameters.AddWithValue("@email", email);
       


            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
                return cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return ex.Message.ToString();
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public string addreview(string username, int productid, string comments,int star)
        {
            var cmd = new SqlCommand("Mob_AddReview", cnn.con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@productid", productid);
            cmd.Parameters.AddWithValue("@comments", comments);
            cmd.Parameters.AddWithValue("@star", star);


            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
                return cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return ex.Message.ToString();
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public string deletewish(string username, int productid)
        {
            var cmd = new SqlCommand("Mob_DeleteWishlist", cnn.con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@productid", productid);
         


            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
                return cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return ex.Message.ToString();
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public string deletecart(string orderGUID, int productid)
        {
            var cmd = new SqlCommand("Mob_DeleteCartlist", cnn.con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@orderGUID", orderGUID);
            cmd.Parameters.AddWithValue("@productid", productid);



            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
                return cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return ex.Message.ToString();
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable MyWishList(string username)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Mywhishlist", cnn.con);
            cmd.Parameters.AddWithValue("@username", username);        
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable GetCharge(string pincode)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_DeliveryCharge", cnn.con);
            cmd.Parameters.AddWithValue("@pincode", pincode);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable GetSchedule()
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_DeliverySchedule", cnn.con);
         
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public void ApplyCoupon(string orderGUID, string userName, string code)
        {
            var cmd = new SqlCommand("Mob_ApplyCoupon", cnn.con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@orderGUID", orderGUID);
            cmd.Parameters.AddWithValue("@UserName", userName);
            cmd.Parameters.AddWithValue("@Code", code);
            try
            {
                if (cmd.Connection.State != ConnectionState.Open) cmd.Connection.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                cmd.Connection.Close();
                cmd.Dispose();
            }
        }
        public DataTable ManageCoupan(string Code)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Coupan", cnn.con);
            cmd.Parameters.AddWithValue("@Code", Code);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable ReviewList(string productid)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_ReviewList", cnn.con);
            cmd.Parameters.AddWithValue("@productid", productid);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable Profile(string username)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Profile", cnn.con);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable MyCartList(string username)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Mycartlist", cnn.con);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable ProductbyCatId(string Action,int catId)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Product_By_CatId", cnn.con);
            cmd.Parameters.AddWithValue("@Action", Action);
            cmd.Parameters.AddWithValue("@Id", catId);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable ProductbystatusId(int statusId)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Product_Deals", cnn.con);
            cmd.Parameters.AddWithValue("@StatusId", statusId);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable ProductRecommended(int statusId,string action)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Product_Recommended", cnn.con);
            cmd.Parameters.AddWithValue("@StatusId", statusId);
            cmd.Parameters.AddWithValue("@action", action);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable ProductbyId(int productId)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Product_By_Id", cnn.con);
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable ProductbySearch(string productName)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Product_By_Name", cnn.con);
            cmd.Parameters.AddWithValue("@Productname", productName);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable ProductDetail(string OrderGUID)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_MyOrder_Product", cnn.con);
            cmd.Parameters.AddWithValue("@OrderGUID", OrderGUID);

            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable MyoderDetail(string username)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_SP_Order_Master", cnn.con);
            cmd.Parameters.AddWithValue("@username", username);
        
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }

        public string Encrypt(string text)
        {
            string EncryptionKey = "E22BA050A0BF9D1D4AAD71F163E9F8A1";
            byte[] clearBytes = Encoding.Unicode.GetBytes(text);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    text = Convert.ToBase64String(ms.ToArray());
                }
            }
            return text;
        }
        public DataTable SelectedOrder(string username,int productId)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_SelectedItem", cnn.con);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@productId", productId);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable Price(string productId)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Specification", cnn.con);
            cmd.Parameters.AddWithValue("@productGUID", productId);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable GetDefaultMessage()
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_GetdefaultMsg_teacher", cnn.con);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;
            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }

        public DataTable GetClasstMaster()
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Category_Parent", cnn.con);
            cmd.CommandType = CommandType.StoredProcedure;


            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;
            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable GetSubClasstMaster(int parentId)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_Category_Child", cnn.con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@parentId", parentId);


            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;
            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }

       
        public string signup(string username, string password)
        {
            var cmd = new SqlCommand("Mob_AddLoginInfo", cnn.con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);
     

            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
                return cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return ex.Message.ToString();
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable SliderList()
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_sliderlist", cnn.con);
         


            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public DataTable IsSignUp(string MobileNo)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_CheckSignUp", cnn.con);
            cmd.Parameters.AddWithValue("@username", MobileNo);


            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
                return dt;

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return dt;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public void UpdateFirebase(string id,string username)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_UpdateFire", cnn.con);
            cmd.Parameters.AddWithValue("@firebaseid", id);
            cmd.Parameters.AddWithValue("@username", username);


            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();
             

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
              
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public void UpdateOrderStatus(string orderGUID, string username,string OrderStatus,string PaymentMode,string ReferenceID)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_UpdateOrder", cnn.con);
            cmd.Parameters.AddWithValue("@orderGUID", orderGUID);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@OrderStatus", OrderStatus);
            cmd.Parameters.AddWithValue("@PaymentMode", PaymentMode);
            cmd.Parameters.AddWithValue("@ReferenceID", ReferenceID);
            cmd.Parameters.AddWithValue("@PaymentDate", DateTime.Now);


            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();


            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();

            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public void logout(string username)
        {
            DataTable dt = new DataTable();
            var cmd = new SqlCommand("Mob_logout", cnn.con);         
            cmd.Parameters.AddWithValue("@username", username);


            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                SqlDataAdapter sqlad = new SqlDataAdapter(cmd);
                sqlad.Fill(dt);
                sqlad.Dispose();
                cmd.Dispose();


            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();

            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }
        public string changesecuritycode(string username, string oldpassword, string newpassword)
        {
            var cmd = new SqlCommand("Mob_change_password", cnn.con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@oldpassword", oldpassword);
            cmd.Parameters.AddWithValue("@newpassword", newpassword);

            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();
                return cmd.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                return ex.Message.ToString();
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Dispose();
                SqlConnection.ClearPool(cmd.Connection);
            }
        }

    
       


        #endregion
    }
}