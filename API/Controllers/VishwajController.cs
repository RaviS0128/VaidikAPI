using APIS.DataClass;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using API.Models;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Text;
using Newtonsoft.Json;

namespace API.Controllers
{
    public class VishwajController : APIController
    {
        string basePath = System.Configuration.ConfigurationManager.AppSettings["baseurl"].ToString();
        #region "Register"
        [HttpPost]
        [Route("app/register/")]
        public Dictionary<string, object> register([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;


            string username = json.username;
            string password = json.password;
         
            try
            {
                if (json.username == null && json.password == null)
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("message", "fail");
                    rowresult.Add("responseData", "Mobile No Or Password is blank");

                    return rowresult;
                }
                else
                {
                    DataTable dtclass = dm.IsSignUp(username);

                    if (dtclass != null && dtclass.Rows.Count > 0)
                    {


                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Mobile No Already Registered");

                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        string result = dm.signup(username, password);
                        if (string.IsNullOrEmpty(result) == false)
                        {

                            rowresult.Clear();
                            rowresult.Add("responseCode", "200");
                            rowresult.Add("message", "Success");
                            rowresult.Add("responseData", result);


                            dm = null;
                            return rowresult;
                        }
                        else
                        {
                            dm = null;
                            rowresult.Clear();
                            rowresult.Add("responseCode", "100");
                            rowresult.Add("message", "fail");
                            rowresult.Add("responseData", "Some Problem found Here !!");

                            return rowresult;
                        }

                    }
                }


            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("message", "fail");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "Login"
        [HttpPost]
        [Route("app/islogin/")]
        public Dictionary<string, object> islogin([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;
            string userpwd = json.userpwd;
            string firebaseid= json.firebaseid;


            List<Users> ObjGetLoginInfolist = new List<Users>();

            try
            {
                if (json != null)
                {

                    if (json.username == null || json.userpwd == null )
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtlogininfo = dm.IsLogin(username, userpwd);

                    if (dtlogininfo != null && dtlogininfo.Rows.Count > 0)
                    {
                        dm.UpdateFirebase(firebaseid,username);
                        foreach (DataRow dr in dtlogininfo.Rows)
                        {
                            Users objGetLoginInfo = new Users();
                            objGetLoginInfo.UserId = Convert.ToInt32(dr["UserId"]);
                            objGetLoginInfo.Username = Convert.ToString(dr["Username"]);
                            //objGetLoginInfo.LastLoginDate = Convert.ToString(dr["LastLockoutDate"]);
                            objGetLoginInfo.Email = Convert.ToString(dr["Email"]);
                            //objGetLoginInfo.CreatedDate = Convert.ToString(dr["LastPasswordChangedDate"]);
                         
                            ObjGetLoginInfolist.Add(objGetLoginInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetLoginInfolist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Username or password is incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "change password"
        [HttpPost]
        [Route("app/changesecuritycode/")]
        public Dictionary<string, object> changesecuritycode([FromBody] JObject jobjdata)
        {

            dynamic json = jobjdata;
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            try
            {
                if (json != null)
                {
                    if (json.username == null || json.oldpassword == null || json.newpassword == null)
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param is null or empty!");
                        return rowresult;
                    }


                    string username = json.username;
                    string oldpassword = json.oldpassword;
                    string newpassword = json.newpassword;
                    string oldpwd = dm.Encrypt(oldpassword);
                    string newpwd = dm.Encrypt(newpassword);
                    var result = dm.changesecuritycode(username, oldpwd, newpwd);

                    if (result != null)
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", result);
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Record not found!");
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param is null or empty.");
                    return rowresult;
                }
            }
            catch
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", "Requested param is null or empty.");
                return rowresult;
            }
        }
        #endregion
        #region "GetMyProfile"
        [HttpPost]
        [Route("app/myprofile/")]
        public Dictionary<string, object> myprofile([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;


            List<Users_Profile> ObjGetProfile = new List<Users_Profile>();

            try
            {
                if (json != null)
                {

                    if (json.username == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtprofileinfo = dm.Profile(username);

                    if (dtprofileinfo != null && dtprofileinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtprofileinfo.Rows)
                        {
                            Users_Profile objGetProfileInfo = new Users_Profile();
                            objGetProfileInfo.UserName = Convert.ToString(dr["UserName"]);
                            objGetProfileInfo.Address = Convert.ToString(dr["Address"]);
                            objGetProfileInfo.City = Convert.ToString(dr["City"]);
                            objGetProfileInfo.InsertDate = Convert.ToDateTime(dr["InsertDate"]);
                            objGetProfileInfo.ContactNumber = Convert.ToString(dr["ContactNumber"]);
                            objGetProfileInfo.Country = Convert.ToString(dr["Country"]);
                            objGetProfileInfo.State = Convert.ToString(dr["State"]);
                            objGetProfileInfo.Pincode = Convert.ToString(dr["Zip"]);
                            objGetProfileInfo.Name = Convert.ToString(dr["ShopName"]);
                            ObjGetProfile.Add(objGetProfileInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetProfile);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "Logout"
        [HttpPost]
        [Route("app/logout/")]
        public Dictionary<string, object> userlogout([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;



            try
            {
                if (json != null)
                {

                    if (json.username == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                  dm.logout(username);
                    rowresult.Clear();
                    rowresult.Add("responseCode", "200");
                    rowresult.Add("message", "Success");
                    rowresult.Add("responseData", "Update Firebase Id");


                    dm = null;
                    return rowresult;

                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "UpdateProfile"
        [HttpPost]
        [Route("app/updateprofile/")]
        public Dictionary<string, object> updateprofile([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;
            string address = json.address;
            string city = json.city;
            string state = json.state;
            string country = json.country;
            string pin = json.pin;
            string contactno = json.contactno;
            string profilename = json.profilename;
            string email = json.email;



            try
            {
                if (json != null)
                {

                    if (json.username == null )
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    string result = dm.addprofile(username, address, city, state, country, pin, contactno, profilename, email);

                    if (string.IsNullOrEmpty(result) == false)
                    {

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("message", "Success");
                        rowresult.Add("responseData", result);


                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Some Problem found Here !!");

                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "Get Category Master"
        [HttpPost]
        [Route("app/getcategory/")]
        public Dictionary<string, object> getcategory([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
        

            List<category_master> ObjClassMaster = new List<category_master>();

            try
            {
               
                 
                    DataTable dtClassMaster = dm.GetClasstMaster();
                    if (dtClassMaster != null && dtClassMaster.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtClassMaster.Rows)
                        {
                            category_master objclsmaster = new category_master();
                           
                            objclsmaster.parent_category_id = Convert.ToInt32(dr["Id"]);                      
                        objclsmaster.parent_category_name = Convert.ToString((dr["Name"]));
                        objclsmaster.parent_category_Icon = Convert.ToString(dr["Icon"]);
                        objclsmaster.IsPublished = Convert.ToBoolean(dr["IsPublished"]);
                        List<SubCategory> objsub = new List<SubCategory>();
                        DataTable dtsub = dm.GetSubClasstMaster(objclsmaster.parent_category_id);
                
                        if (dtsub != null && dtsub.Rows.Count > 0)
                        {
                            foreach (DataRow dr1 in dtsub.Rows)
                            {
                                SubCategory objSubCat = new SubCategory();
                                objSubCat.category_id = Convert.ToInt32(dr1["Id"]);
                                objSubCat.category_name = Convert.ToString(dr1["Name"]).Trim();
                                objSubCat.Icon = Convert.ToString(dr1["Icon"]);
                                objSubCat.IsPublished = Convert.ToBoolean(dr1["IsPublished"]);
                                objsub.Add(objSubCat);
                            }
                        }
                        objclsmaster.subCategories = objsub;
                        ObjClassMaster.Add(objclsmaster);
                        }
                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjClassMaster);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "No Data Available!!");
                        dm = null;
                        return rowresult;
                    }
             

            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "AllProductByCategory"
        [HttpPost]
        [Route("app/productbycatId/")]
        public Dictionary<string, object> productbycatId([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            int catId = json.catId;
            string Action = json.action;
            string username = json.username;
            //int numberofrows = json.rows;
            //int skiprows = json.skiprows;
            //int currentpage = json.curpage;


            List<f_getproducts_By_ProductId> ObjGetProductInfolist = new List<f_getproducts_By_ProductId>();

            try
            {
                if (json != null)
                {

                    if (json.catId == null || json.action == null || json.username==null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtinfo = dm.ProductbyCatId(Action, catId);

                    if (dtinfo != null && dtinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtinfo.Rows)
                        {
                            f_getproducts_By_ProductId objGetProductInfo = new f_getproducts_By_ProductId();
                            objGetProductInfo.ProductId = Convert.ToInt32(dr["ProductId"]);
                            //string hindi = Convert.ToString(dr["ProductName"]);
                            //string[] hname = hindi.Split('-');
                            objGetProductInfo.ProductName = Convert.ToString(dr["ProductName"]);
                            //objGetProductInfo.ProductName_Hindi = hname[1];
                            objGetProductInfo.OldPrice = Convert.ToDecimal(dr["OldPrice"]);
                            objGetProductInfo.Price = Convert.ToDecimal(dr["Price"]);
                            objGetProductInfo.image = Convert.ToString(dr["image"]);
                            objGetProductInfo.ProductStartDate = Convert.ToDateTime(dr["ProductStartDate"]);
                            objGetProductInfo.ProductEndDate = Convert.ToDateTime(dr["ProductEndDate"]);
                            objGetProductInfo.Description = Convert.ToString(dr["Description"]);
                            objGetProductInfo.ShortDescription = Convert.ToString(dr["ShortDescription"]);
                            objGetProductInfo.URLPath = Convert.ToString(dr["URLPath"]);
                            objGetProductInfo.totalpick = Convert.ToInt32(dr["totalpick"]);
                            objGetProductInfo.status = Convert.ToString(dr["deals"]);
                            objGetProductInfo.IsPublished = Convert.ToBoolean(dr["IsPublished"]);
                            objGetProductInfo.Category_Id = Convert.ToInt32(dr["Category_Id"]);
                            objGetProductInfo.maincatid = Convert.ToInt32(dr["maincatid"]);
                            objGetProductInfo.ProductGUID = (dr["ProductGUID"]).ToString();

                            List<Product_Price_New> objpricelist = new List<Product_Price_New>();
                            DataTable dtprice = dm.Price(objGetProductInfo.ProductGUID);

                            if (dtprice != null && dtprice.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtprice.Rows)
                                {
                                    Product_Price_New objprice = new Product_Price_New();
                                    if (!string.IsNullOrEmpty((dr1["ProductSpecificationId"]).ToString()))
                                    {
                                        objprice.ProductSpecificationId = Convert.ToInt32(dr1["ProductSpecificationId"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["SpecificationName"]).ToString()))
                                    {
                                        objprice.Specification = Convert.ToString(dr1["SpecificationName"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["Price"]).ToString()))
                                    {
                                        objprice.price = Convert.ToInt32(dr1["Price"]);
                                    }
                                    objpricelist.Add(objprice);
                                }
                            }
                            objGetProductInfo.product_Price_s = objpricelist;
                            List<SelectedItem> selectedlist = new List<SelectedItem>();
                            DataTable dtselected = dm.SelectedOrder(username, objGetProductInfo.ProductId);
                        
                            if (dtselected != null && dtselected.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtselected.Rows)
                                {
                                    SelectedItem objselect = new SelectedItem();
                                    if (!string.IsNullOrEmpty((dr1["ProductSpecificationId"]).ToString()))
                                    {
                                        objselect.SelectedSpecificationId = Convert.ToInt32(dr1["ProductSpecificationId"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["QTY"]).ToString()))
                                    {
                                        objselect.selectedQty = Convert.ToInt32(dr1["QTY"]);
                                    }
                                 
                                    selectedlist.Add(objselect);
                                }
                            }
                            objGetProductInfo.selectedItems = selectedlist;

                            ObjGetProductInfolist.Add(objGetProductInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetProductInfolist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "AllProductByProductId"
        [HttpPost]
        [Route("app/productbyproId/")]
        public Dictionary<string, object> productbyproId([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            int productId = json.productid;
            string username = json.username;
            //int numberofrows = json.rows;
            //int skiprows = json.skiprows;
            //int currentpage = json.curpage;


            List<f_getproducts_By_ProductId> ObjGetProductInfolist = new List<f_getproducts_By_ProductId>();

            try
            {
                if (json != null)
                {

                    if (json.productid == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtinfo = dm.ProductbyId(productId);

                    if (dtinfo != null && dtinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtinfo.Rows)
                        {
                            f_getproducts_By_ProductId objGetProductInfo = new f_getproducts_By_ProductId();
                            objGetProductInfo.ProductId = Convert.ToInt32(dr["ProductId"]);
                            //string hindi = Convert.ToString(dr["ProductName"]);
                            //string[] hname = hindi.Split('-');
                            objGetProductInfo.ProductName = Convert.ToString(dr["ProductName"]);
                            //objGetProductInfo.ProductName_Hindi = hname[1];
                            objGetProductInfo.OldPrice = Convert.ToDecimal(dr["OldPrice"]);
                            objGetProductInfo.Price = Convert.ToDecimal(dr["Price"]);
                            objGetProductInfo.image = Convert.ToString(dr["image"]);
                            objGetProductInfo.ProductStartDate = Convert.ToDateTime(dr["ProductStartDate"]);
                            objGetProductInfo.ProductEndDate = Convert.ToDateTime(dr["ProductEndDate"]);
                            objGetProductInfo.Description = Convert.ToString(dr["Description"]);
                            objGetProductInfo.ShortDescription = Convert.ToString(dr["ShortDescription"]);
                            objGetProductInfo.URLPath = Convert.ToString(dr["URLPath"]);
                            objGetProductInfo.totalpick = Convert.ToInt32(dr["totalpick"]);
                            objGetProductInfo.status = Convert.ToString(dr["deals"]);
                            objGetProductInfo.IsPublished = Convert.ToBoolean(dr["IsPublished"]);
                            objGetProductInfo.Category_Id = Convert.ToInt32(dr["Category_Id"]);
                            objGetProductInfo.maincatid = Convert.ToInt32(dr["maincatid"]);
                            objGetProductInfo.ProductGUID = (dr["ProductGUID"]).ToString();
                         
                            List<Product_Price_New> objpricelist = new List<Product_Price_New>();
                            DataTable dtprice = dm.Price(objGetProductInfo.ProductGUID);

                            if(dtprice != null && dtprice.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtprice.Rows)
                                {
                                    Product_Price_New objprice = new Product_Price_New();
                                    if (!string.IsNullOrEmpty((dr1["ProductSpecificationId"]).ToString()))
                                    {
                                        objprice.ProductSpecificationId = Convert.ToInt32(dr1["ProductSpecificationId"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["SpecificationName"]).ToString()))
                                    {
                                        objprice.Specification = Convert.ToString(dr1["SpecificationName"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["Price"]).ToString()))
                                    {
                                        objprice.price = Convert.ToInt32(dr1["Price"]);
                                    }
                                    objpricelist.Add(objprice);
                                }
                            }
                            objGetProductInfo.product_Price_s = objpricelist;
                            List<SelectedItem> selectedlist = new List<SelectedItem>();
                            DataTable dtselected = dm.SelectedOrder(username, objGetProductInfo.ProductId);

                            if (dtselected != null && dtselected.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtselected.Rows)
                                {
                                    SelectedItem objselect = new SelectedItem();
                                    if (!string.IsNullOrEmpty((dr1["ProductSpecificationId"]).ToString()))
                                    {
                                        objselect.SelectedSpecificationId = Convert.ToInt32(dr1["ProductSpecificationId"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["QTY"]).ToString()))
                                    {
                                        objselect.selectedQty = Convert.ToInt32(dr1["QTY"]);
                                    }

                                    selectedlist.Add(objselect);
                                }
                            }
                            objGetProductInfo.selectedItems = selectedlist;
                            ObjGetProductInfolist.Add(objGetProductInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetProductInfolist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "AllProductByStatusId"
        [HttpPost]
        [Route("app/productbystatusId/")]
        public Dictionary<string, object> productbystatusId([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            int statusId = json.statusid;
            string username = json.username;
            //int numberofrows = json.rows;
            //int skiprows = json.skiprows;
            //int currentpage = json.curpage;


            List<f_getproducts_By_ProductId> ObjGetProductInfolist = new List<f_getproducts_By_ProductId>();

            try
            {
                if (json != null)
                {

                    if (json.statusid == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtinfo = dm.ProductbystatusId(statusId);

                    if (dtinfo != null && dtinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtinfo.Rows)
                        {
                            f_getproducts_By_ProductId objGetProductInfo = new f_getproducts_By_ProductId();
                            objGetProductInfo.ProductId = Convert.ToInt32(dr["ProductId"]);
                            //string hindi = Convert.ToString(dr["ProductName"]);
                            //string[] hname = hindi.Split('-');
                            objGetProductInfo.ProductName = Convert.ToString(dr["ProductName"]);
                            //objGetProductInfo.ProductName_Hindi = hname[1];
                            objGetProductInfo.OldPrice = Convert.ToDecimal(dr["OldPrice"]);
                            objGetProductInfo.Price = Convert.ToDecimal(dr["Price"]);
                            objGetProductInfo.image = Convert.ToString(dr["image"]);
                            objGetProductInfo.ProductStartDate = Convert.ToDateTime(dr["ProductStartDate"]);
                            objGetProductInfo.ProductEndDate = Convert.ToDateTime(dr["ProductEndDate"]);
                            objGetProductInfo.Description = Convert.ToString(dr["Description"]);
                            objGetProductInfo.ShortDescription = Convert.ToString(dr["ShortDescription"]);
                            objGetProductInfo.URLPath = Convert.ToString(dr["URLPath"]);
                            objGetProductInfo.totalpick = Convert.ToInt32(dr["totalpick"]);
                            objGetProductInfo.status = Convert.ToString(dr["deals"]);
                            objGetProductInfo.IsPublished = Convert.ToBoolean(dr["IsPublished"]);
                            objGetProductInfo.Category_Id = Convert.ToInt32(dr["Category_Id"]);
                            objGetProductInfo.maincatid = Convert.ToInt32(dr["maincatid"]);
                            objGetProductInfo.ProductGUID = (dr["ProductGUID"]).ToString();

                            List<Product_Price_New> objpricelist = new List<Product_Price_New>();
                            DataTable dtprice = dm.Price(objGetProductInfo.ProductGUID);

                            if (dtprice != null && dtprice.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtprice.Rows)
                                {
                                    Product_Price_New objprice = new Product_Price_New();
                                    if (!string.IsNullOrEmpty((dr1["ProductSpecificationId"]).ToString()))
                                    {
                                        objprice.ProductSpecificationId = Convert.ToInt32(dr1["ProductSpecificationId"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["SpecificationName"]).ToString()))
                                    {
                                        objprice.Specification = Convert.ToString(dr1["SpecificationName"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["Price"]).ToString()))
                                    {
                                        objprice.price = Convert.ToInt32(dr1["Price"]);
                                    }
                                    objpricelist.Add(objprice);
                                }
                            }
                            objGetProductInfo.product_Price_s = objpricelist;
                            List<SelectedItem> selectedlist = new List<SelectedItem>();
                            DataTable dtselected = dm.SelectedOrder(username, objGetProductInfo.ProductId);

                            if (dtselected != null && dtselected.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtselected.Rows)
                                {
                                    SelectedItem objselect = new SelectedItem();
                                    if (!string.IsNullOrEmpty((dr1["ProductSpecificationId"]).ToString()))
                                    {
                                        objselect.SelectedSpecificationId = Convert.ToInt32(dr1["ProductSpecificationId"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["QTY"]).ToString()))
                                    {
                                        objselect.selectedQty = Convert.ToInt32(dr1["QTY"]);
                                    }

                                    selectedlist.Add(objselect);
                                }
                            }
                            objGetProductInfo.selectedItems = selectedlist;

                            ObjGetProductInfolist.Add(objGetProductInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetProductInfolist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "AddWishList"
        [HttpPost]
        [Route("app/addwishlist/")]
        public Dictionary<string, object> addwishlist([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;
            string ip = json.ip;
            int productid = json.productid;



            try
            {
                if (json != null)
                {

                    if (json.username == null || json.productid == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    string result = dm.addwish(username,productid,ip);

                    if (string.IsNullOrEmpty(result) == false)
                    {

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("message", "Success");
                        rowresult.Add("responseData", result);


                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Some Problem found Here !!");

                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "MyWishList"
        [HttpPost]
        [Route("app/mywishlist/")]
        public Dictionary<string, object> wishlist([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;
      

            List<f_getproducts> ObjGetProductInfolist = new List<f_getproducts>();

            try
            {
                if (json != null)
                {

                    if (json.username == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtlogininfo = dm.MyWishList(username);

                    if (dtlogininfo != null && dtlogininfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtlogininfo.Rows)
                        {
                            f_getproducts objGetProductInfo = new f_getproducts();
                            objGetProductInfo.ProductId = Convert.ToInt32(dr["ProductId"]);
                            //string hindi = Convert.ToString(dr["ProductName"]);
                            //string[] hname = hindi.Split('-');
                            objGetProductInfo.ProductName = Convert.ToString(dr["ProductName"]);
                            //objGetProductInfo.ProductName_Hindi = hname[1];
                            objGetProductInfo.Price = Convert.ToDecimal(dr["Price"]);
                            objGetProductInfo.OldPrice = Convert.ToDecimal(dr["OldPrice"]);
                            objGetProductInfo.image = Convert.ToString(dr["CoverImage"]);
                            objGetProductInfo.InsertDate = Convert.ToDateTime(dr["InsertDate"]);

                            ObjGetProductInfolist.Add(objGetProductInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetProductInfolist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "DeleteWishList"
        [HttpPost]
        [Route("app/removewishlist/")]
        public Dictionary<string, object> removewishlist([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;           
            int productid = json.productid;


            try
            {
                if (json != null)
                {

                    if (json.username == null || json.productid == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    string result = dm.deletewish(username, productid);

                    if (string.IsNullOrEmpty(result) == false)
                    {

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("message", "Success");
                        rowresult.Add("responseData", result);


                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Some Problem found Here !!");

                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "MyCart"
        [HttpPost]
        [Route("app/mycart/")]
        public Dictionary<string, object> cart([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;


            List<cartlist> ObjcartInfolist = new List<cartlist>();

            try
            {
                if (json != null)
                {

                    if (json.username == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtcartinfo = dm.MyCartList(username);

                    if (dtcartinfo != null && dtcartinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtcartinfo.Rows)
                        {
                            cartlist objGetProductInfo = new cartlist();
                            objGetProductInfo.ProductId = Convert.ToInt32(dr["ProductId"]);
                            DataTable dtinfo = dm.ProductbyId(objGetProductInfo.ProductId);
                            if (dtinfo != null && dtinfo.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtinfo.Rows)
                                {
                                    //objGetProductInfo.ProductName = Convert.ToString(dr1["ProductName"]);
                                    //string hindi = Convert.ToString(dr1["ProductName"]);
                                    //string[] hname = hindi.Split('-');
                                    objGetProductInfo.ProductName = Convert.ToString(dr1["ProductName"]);
                                    //objGetProductInfo.ProductName_Hindi = hname[1];
                                    objGetProductInfo.ProductGUID = Convert.ToString(dr1["ProductGUID"]);
                                    objGetProductInfo.image = Convert.ToString(dr1["image"]);
                                }
                                
                            }
                               
                            objGetProductInfo.Price = Convert.ToDecimal(dr["Price"]);
                            objGetProductInfo.Qty = Convert.ToInt32(dr["QTY"]);
                            objGetProductInfo.orderid = Convert.ToInt32(dr["OrderId"]);
                            objGetProductInfo.orderGUID = Convert.ToString(dr["OrderGUID"]);
                            objGetProductInfo.SelectSpecificationId = Convert.ToInt32(dr["ProductSpecificationId"]);
                            List<Product_Price_New> objpricelist = new List<Product_Price_New>();
                            DataTable dtprice = dm.Price(objGetProductInfo.ProductGUID);

                            if (dtprice != null && dtprice.Rows.Count > 0)
                            {
                                foreach (DataRow dr2 in dtprice.Rows)
                                {
                                    Product_Price_New objprice = new Product_Price_New();
                                    if (!string.IsNullOrEmpty((dr2["ProductSpecificationId"]).ToString()))
                                    {
                                        objprice.ProductSpecificationId = Convert.ToInt32(dr2["ProductSpecificationId"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr2["SpecificationName"]).ToString()))
                                    {
                                        objprice.Specification = Convert.ToString(dr2["SpecificationName"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr2["Price"]).ToString()))
                                    {
                                        objprice.price = Convert.ToInt32(dr2["Price"]);
                                    }
                                    objpricelist.Add(objprice);
                                }
                            }
                            objGetProductInfo.product_Price_s = objpricelist;
                        

                            ObjcartInfolist.Add(objGetProductInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjcartInfolist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Data Not Found!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
       
        #region "AddReview"
        [HttpPost]
        [Route("app/addreview/")]
        public Dictionary<string, object> addreview([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;           
            int productid = json.productid;
            string comments = json.comments;
            int star = json.star;



            try
            {
                if (json != null)
                {

                    if (json.username == null || json.productid || json.comments || json.star )
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    string result = dm.addreview(username, productid, comments, star);

                    if (string.IsNullOrEmpty(result) == false)
                    {

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("message", "Success");
                        rowresult.Add("responseData", result);


                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Some Problem found Here !!");

                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "GetReview"
        [HttpPost]
        [Route("app/getreviewlist/")]
        public Dictionary<string, object> getreviewlist([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string productid = json.productid;


            List<Review> ObjGetReviewlist = new List<Review>();

            try
            {
                if (json != null)
                {

                    if (json.productid == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtreviewinfo = dm.ReviewList(productid);

                    if (dtreviewinfo != null && dtreviewinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtreviewinfo.Rows)
                        {
                            Review objGetReviewInfo = new Review();
                            objGetReviewInfo.UserName = Convert.ToString(dr["UserName"]);
                            objGetReviewInfo.Comments = Convert.ToString(dr["Comments"]);
                            objGetReviewInfo.Star = Convert.ToInt32(dr["Star"]);                         
                            objGetReviewInfo.InsertDate = Convert.ToDateTime(dr["InsertDate"]);

                            ObjGetReviewlist.Add(objGetReviewInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetReviewlist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "GetSlider"
        [HttpPost]
        [Route("app/getofferslider/")]
        public Dictionary<string, object> getofferslider([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
         


            List<Slider> ObjGetSliderlist = new List<Slider>();

            try
            {
            
                    DataTable dtsliderinfo = dm.SliderList();

                    if (dtsliderinfo != null && dtsliderinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtsliderinfo.Rows)
                        {
                            Slider objGetSliderInfo = new Slider();
                            objGetSliderInfo.Aid = Convert.ToInt32(dr["AdId"]);
                            objGetSliderInfo.Image = Convert.ToString(dr["Image"]);                       
                            objGetSliderInfo.StartDate = Convert.ToDateTime(dr["StartDate"]);
                            objGetSliderInfo.EndDate = Convert.ToDateTime(dr["EndDate"]);
                            objGetSliderInfo.Status = Convert.ToString(dr["Status"]);                        

                            ObjGetSliderlist.Add(objGetSliderInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetSliderlist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
              
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "MyOrder"
        [HttpPost]
        [Route("app/myorder/")]
        public Dictionary<string, object> myorder([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;
        
            try
            {
                List<myorder> ObjGetOrderInfolist = new List<myorder>();
                if (json != null)
                {

                    if (json.username == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtinfo = dm.MyoderDetail(username);

                    if (dtinfo != null && dtinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtinfo.Rows)
                        {
                            myorder objGetOrderInfo = new myorder();
                            objGetOrderInfo.orderid = Convert.ToString(dr["orderid"]);
                            objGetOrderInfo.OrderGUID = Convert.ToString(dr["OrderGUID"]);
                            objGetOrderInfo.orderdeliverystatus = Convert.ToString(dr["orderdeliverystatus"]);
                            //objGetOrderInfo.orderdeliverystatusdate = Convert.ToString(dr["orderdeliverystatusdate"]);
                            objGetOrderInfo.orderdate = Convert.ToDateTime(dr["orderdate"]);
                            if((Convert.ToString(dr["totalPrice"])) !="")
                                {
                                objGetOrderInfo.totalPrice = Convert.ToDecimal(dr["totalPrice"]);
                            }
                                                  
                           

                            List<myorderproduct> objproductlist = new List<myorderproduct>();
                            DataTable dtproduct = dm.ProductDetail(objGetOrderInfo.OrderGUID);

                            if (dtproduct != null && dtproduct.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtproduct.Rows)
                                {
                                    myorderproduct objproduct = new myorderproduct();

                                    objproduct.productid = Convert.ToInt32(dr1["ProductId"]);
                                    //string hindi = Convert.ToString(dr1["ProductName"]);
                                    //string[] hname = hindi.Split('-');
                                    objproduct.productname = Convert.ToString(dr1["ProductName"]);
                                    //objproduct.productname_Hindi = hname[1];
                                    //objproduct.productname = Convert.ToString(dr1["ProductName"]);
                                    objproduct.price = Convert.ToDecimal(dr1["Price"]);
                                    objproduct.qty= Convert.ToInt32(dr1["QTY"]);
                                    if (!string.IsNullOrEmpty((dr1["ProductSpecificationId"]).ToString()))
                                    {
                                        objproduct.SelectedId = Convert.ToInt32(dr1["ProductSpecificationId"]);
                                    }
                                    objproduct.ProductGUID= Convert.ToString(dr1["ProductGUID"]);

                                    List<Product_Price_New> objpricelist = new List<Product_Price_New>();
                                    DataTable dtprice = dm.Price(objproduct.ProductGUID);

                                    if (dtprice != null && dtprice.Rows.Count > 0)
                                    {
                                        foreach (DataRow dr2 in dtprice.Rows)
                                        {
                                            Product_Price_New objprice = new Product_Price_New();
                                            if (!string.IsNullOrEmpty((dr2["ProductSpecificationId"]).ToString()))
                                            {
                                                objprice.ProductSpecificationId = Convert.ToInt32(dr2["ProductSpecificationId"]);
                                            }
                                            if (!string.IsNullOrEmpty((dr2["SpecificationName"]).ToString()))
                                            {
                                                objprice.Specification = Convert.ToString(dr2["SpecificationName"]);
                                            }
                                            if (!string.IsNullOrEmpty((dr2["Price"]).ToString()))
                                            {
                                                objprice.price = Convert.ToInt32(dr2["Price"]);
                                            }
                                            objpricelist.Add(objprice);
                                        }
                                        
                                    }
                                    objproduct.product_Price_s=objpricelist;
                                    objproductlist.Add(objproduct);
                                }
                            }

                            objGetOrderInfo.GetMyorderproducts = objproductlist;
                            ObjGetOrderInfolist.Add(objGetOrderInfo);

                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetOrderInfolist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Some Problem found Here !!");

                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion

        #region "AddCartList"
        [HttpPost]
        [Route("app/addcartlist/")]
        public Dictionary<string, object> addcartlist([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;         
            string orderGUID = json.orderGUID;
            int productid = json.productid;
            decimal price = json.price;
            //int deliveryfees = json.deliveryfees;
            int qty = json.qty;
            int ProductSpecificationId = json.ProductSpecificationId;
            string username = json.username;
            string type = json.type;



            try
            {
                if (json != null)
                {

                    if (json.qty == null || json.productid == null || json.ProductSpecificationId == null  || json.username==null || json.type==null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }
                    string Id = string.Empty;
                    string result = string.Empty;
                    
                  if (json.orderGUID == null)
                    {
                      
                       DataTable orderid = dm.MasterOrderID();
                        if(orderid != null && orderid.Rows.Count > 0)
                        {
                             Id = orderid.Rows[0]["OrderGUID"].ToString();
                            result = dm.addcart(Id, productid, price, qty, ProductSpecificationId, username,type);

                        }
                        else
                        {
                            dm = null;
                            rowresult.Clear();
                            rowresult.Add("responseCode", "100");
                            rowresult.Add("responseData", "OrderId Issue!!");
                            return rowresult;
                        }

                    }
                    else
                    {
                        //DataTable dtcheck = dm.CheckEntry(orderGUID, productid,username);
                        //if(dtcheck.Rows.Count>0)
                        //{

                        //}
                        //else
                        //{
                            result = dm.addcart(orderGUID, productid, price, qty, ProductSpecificationId, username, type);
                            Id = orderGUID;
                        //}
                    
                    }

                    if (string.IsNullOrEmpty(result) == false)
                    {

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("message", "Success");
                        rowresult.Add("responseData", Id);


                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Some Problem found Here !!");

                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "DeletecartList"
        [HttpPost]
        [Route("app/removecartlist/")]
        public Dictionary<string, object> removecartlist([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string orderGUID = json.orderGUID;
            int productid = json.productid;


            try
            {
                if (json != null)
                {

                    if (json.orderGUID == null || json.productid == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    string result = dm.deletecart(orderGUID, productid);

                    if (string.IsNullOrEmpty(result) == false)
                    {

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("message", "Success");
                        rowresult.Add("responseData", result);


                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Some Problem found Here !!");

                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "Checkout"
        [HttpPost]
        [Route("app/checkout/")]
        public Dictionary<string, object> checkout([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string orderGUID = json.orderGUID;
            string FirstName = json.FirstName;
            string LastName = json.LastName;
            string Address = json.Address;
            string Landmark = json.Landmark;
            string City = json.City;
            string Pincode = json.Pincode;
            string Contactnumber = json.Contactnumber;
            string UserName = json.UserName;
            string OrderStatus = json.OrderStatus;
            string PaymentMode = json.PaymentMode;
            string ReferenceID = json.ReferenceID;
            decimal Delivery_Charge = json.deliverycharge;
            string Delivery_Date = json.deliverydate;
            string Delivery_Slot = json.deliveryslot;

            try
            {
                if (json != null)
                {

                    if (json.orderGUID == null || json.UserName == null || json.OrderStatus == null || json.PaymentMode == null || json.ReferenceID == null || json.City == null || json.Pincode == null || json.Contactnumber == null || json.Landmark == null || json.Address == null || json.LastName == null || json.FirstName == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }
                    

                    string result = dm.addshipping(orderGUID, FirstName, LastName, Address, Landmark, City, Pincode, Contactnumber, UserName, Delivery_Charge, Delivery_Date, Delivery_Slot);

                    

                    if (string.IsNullOrEmpty(result) == false)
                    {
                        dm.UpdateOrderStatus(orderGUID,UserName,OrderStatus,PaymentMode,ReferenceID);
                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("message", "Success");
                        rowresult.Add("responseData", result);


                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Some Problem found Here !!");

                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "ManagePincode"
        [HttpPost]
        [Route("app/pincode/")]
        public Dictionary<string, object> pincode([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string pincode = json.pincode;


            List<DeliveryCharge> ObjGetPincodelist = new List<DeliveryCharge>();

            try
            {
                if (json != null)
                {

                    if (json.pincode == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtinfo = dm.GetCharge(pincode);

                    if (dtinfo != null && dtinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtinfo.Rows)
                        {
                            DeliveryCharge objGetPincodeInfo = new DeliveryCharge();
                           
                            objGetPincodeInfo.pincode = Convert.ToString(dr["Pincode"]);
                            objGetPincodeInfo.charge = Convert.ToDecimal(dr["Charge"]);
                            objGetPincodeInfo.status = Convert.ToInt32(dr["Status"]);


                            ObjGetPincodelist.Add(objGetPincodeInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetPincodelist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "ManageSchedule"
        [HttpPost]
        [Route("app/schedule")]
        public Dictionary<string, object> schedule([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
        


            List<DeliverySchedule> ObjGetSchedulelist = new List<DeliverySchedule>();

            try
            {
               

                    DataTable dtinfo = dm.GetSchedule();

                    if (dtinfo != null && dtinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtinfo.Rows)
                        {
                            DeliverySchedule objGetScheduleInfo = new DeliverySchedule();

                            objGetScheduleInfo.scheduledate = Convert.ToString(dr["Delivery_Date"]);
                            objGetScheduleInfo.Firsttslot = Convert.ToString(dr["Slot_I"]);
                            objGetScheduleInfo.Secondslot = Convert.ToString(dr["Slot_II"]);
                            objGetScheduleInfo.Thirdtslot = Convert.ToString(dr["Slot_III"]);
                            objGetScheduleInfo.Fourthslot = Convert.ToString(dr["Slot_IV"]);
                            objGetScheduleInfo.Fifthslot = Convert.ToString(dr["Slot_V"]);
                          


                            ObjGetSchedulelist.Add(objGetScheduleInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetSchedulelist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
              
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "ManageCoupan"
        [HttpPost]
        [Route("app/coupan")]
        public Dictionary<string, object> coupancode([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string code = json.code;


            List<ManageCoupan> ObjGetCoupanlist = new List<ManageCoupan>();

            try
            {
                if (json != null)
                {

                    if (json.code == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    DataTable dtinfo = dm.ManageCoupan(code);

                    if (dtinfo != null && dtinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtinfo.Rows)
                        {
                            ManageCoupan objGetCoupanInfo = new ManageCoupan();

                            objGetCoupanInfo.Startdate = Convert.ToDateTime(dr["Start_Date"]);
                            objGetCoupanInfo.Enddate = Convert.ToDateTime(dr["End_Date"]);
                            objGetCoupanInfo.Code = Convert.ToString(dr["Code"]);
                            objGetCoupanInfo.CodeType = Convert.ToString(dr["Type"]);
                            objGetCoupanInfo.Value = Convert.ToDecimal(dr["Value"]);
                            objGetCoupanInfo.No_Of_Uses = Convert.ToInt32(dr["Uses_No"]);
                            objGetCoupanInfo.status = Convert.ToInt32(dr["Status"]);



                            ObjGetCoupanlist.Add(objGetCoupanInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetCoupanlist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "MakePayment"
        [HttpPost]
        [Route("app/makepayment/")]
        public Dictionary<string, object> makepayment([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string order_id = json.orderGUID;
            decimal amount = json.amount;
            string access_code = "AVMA65JA88AZ63AMZA";

            List<InitiatPayment> ObjGetPlist = new List<InitiatPayment>();
            try
            {
                if (json != null)
                {

                    if (json.orderGUID == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param null or empty!!");
                        return rowresult;
                    }

                    string plaintext= "merchant_id=783660&order_id=" + order_id + "&redirect_url=www.vishwaj.in&cancel_url=www.vishwaj.in&amount=" + amount +"&currency=INR";
                  
                    string val = dm.Encrypt(plaintext);

                    if (string.IsNullOrEmpty(val) == false)
                    {
                        InitiatPayment objInfo = new InitiatPayment();
                        objInfo.order_id = order_id;
                        objInfo.access_code = access_code;
                        objInfo.enc_val = val;
                        ObjGetPlist.Add(objInfo);
                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("message", "Success");
                        rowresult.Add("responseData", ObjGetPlist);


                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("message", "fail");
                        rowresult.Add("responseData", "Some Problem found Here !!");

                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
        #region "AllProductBySearch"
        [HttpPost]
        [Route("app/productbysearch/")]
        public Dictionary<string, object> productbysearch([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string productName = json.productname;
            string username = json.username;
          


            List<f_getproducts_By_ProductId> ObjGetProductInfolist = new List<f_getproducts_By_ProductId>();

            try
            {
                if (json != null)
                {

                    if (json.productname == null)
                    {
                        dm = null;
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Please Enter Product Name");
                        return rowresult;
                    }

                    DataTable dtinfo = dm.ProductbySearch(productName);

                    if (dtinfo != null && dtinfo.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtinfo.Rows)
                        {
                            f_getproducts_By_ProductId objGetProductInfo = new f_getproducts_By_ProductId();
                            objGetProductInfo.ProductId = Convert.ToInt32(dr["ProductId"]);
                            //string hindi= Convert.ToString(dr["ProductName"]);
                            //string[] hname = hindi.Split('-');
                            objGetProductInfo.ProductName = Convert.ToString(dr["ProductName"]);
                            //objGetProductInfo.ProductName_Hindi = hname[1];
                            objGetProductInfo.OldPrice = Convert.ToDecimal(dr["OldPrice"]);
                            objGetProductInfo.Price = Convert.ToDecimal(dr["Price"]);
                            objGetProductInfo.image = Convert.ToString(dr["image"]);
                            objGetProductInfo.ProductStartDate = Convert.ToDateTime(dr["ProductStartDate"]);
                            objGetProductInfo.ProductEndDate = Convert.ToDateTime(dr["ProductEndDate"]);
                            objGetProductInfo.Description = Convert.ToString(dr["Description"]);
                            objGetProductInfo.ShortDescription = Convert.ToString(dr["ShortDescription"]);
                            objGetProductInfo.URLPath = Convert.ToString(dr["URLPath"]);
                            //objGetProductInfo.totalpick = Convert.ToInt32(dr["totalpick"]);
                            //objGetProductInfo.status = Convert.ToString(dr["deals"]);
                            objGetProductInfo.IsPublished = Convert.ToBoolean(dr["IsPublished"]);
                            objGetProductInfo.Category_Id = Convert.ToInt32(dr["Category_Id"]);
                            objGetProductInfo.maincatid = Convert.ToInt32(dr["maincatid"]);
                            objGetProductInfo.ProductGUID = (dr["ProductGUID"]).ToString();

                            List<Product_Price_New> objpricelist = new List<Product_Price_New>();
                            DataTable dtprice = dm.Price(objGetProductInfo.ProductGUID);

                            if (dtprice != null && dtprice.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtprice.Rows)
                                {
                                    Product_Price_New objprice = new Product_Price_New();
                                    if (!string.IsNullOrEmpty((dr1["ProductSpecificationId"]).ToString()))
                                    {
                                        objprice.ProductSpecificationId = Convert.ToInt32(dr1["ProductSpecificationId"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["SpecificationName"]).ToString()))
                                    {
                                        objprice.Specification = Convert.ToString(dr1["SpecificationName"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["Price"]).ToString()))
                                    {
                                        objprice.price = Convert.ToInt32(dr1["Price"]);
                                    }
                                    objpricelist.Add(objprice);
                                }
                            }
                            objGetProductInfo.product_Price_s = objpricelist;
                            List<SelectedItem> selectedlist = new List<SelectedItem>();
                            DataTable dtselected = dm.SelectedOrder(username, objGetProductInfo.ProductId);

                            if (dtselected != null && dtselected.Rows.Count > 0)
                            {
                                foreach (DataRow dr1 in dtselected.Rows)
                                {
                                    SelectedItem objselect = new SelectedItem();
                                    if (!string.IsNullOrEmpty((dr1["ProductSpecificationId"]).ToString()))
                                    {
                                        objselect.SelectedSpecificationId = Convert.ToInt32(dr1["ProductSpecificationId"]);
                                    }
                                    if (!string.IsNullOrEmpty((dr1["QTY"]).ToString()))
                                    {
                                        objselect.selectedQty = Convert.ToInt32(dr1["QTY"]);
                                    }

                                    selectedlist.Add(objselect);
                                }
                            }
                            objGetProductInfo.selectedItems = selectedlist;
                            ObjGetProductInfolist.Add(objGetProductInfo);
                        }

                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", ObjGetProductInfolist);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Incorrect!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    dm = null;
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param null or empty!!");
                    return rowresult;
                }
            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion
    }
}