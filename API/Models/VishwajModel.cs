using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace API.Models
{
    public class VishwajModel
    {
    }
	public class category_master
	{
		
	
		public int parent_category_id { get; set; }
		public string parent_category_name { get; set; }
		public string parent_category_Icon { get; set; }
		public bool IsPublished { get; set; }
		public IList<SubCategory> subCategories { get; set; }
	

	
	}
	public class SubCategory
    {
		public int category_id { get; set; }
		public string category_name { get; set; }
		public string Icon { get; set; }
		public string Banner { get; set; }
		public bool IsPublished { get; set; }
	}
	public class Customer_Wishlist
	{
		public int WishlistId { get; set; }
		public int ProductId { get; set; }
		public string UserName { get; set; }
		public DateTime InsertDate { get; set; }
		public string IP { get; set; }

	
	}
	public class Order_Basic
	{
		public int OrderId { get; set; }
		public Guid OrderGUID { get; set; }
		public int ProductId { get; set; }
		public int QTY { get; set; }
		public decimal Price { get; set; }
		public decimal Tax { get; set; }
		public decimal DeliveryFees { get; set; }
		public decimal VAT { get; set; }
		public string Comments { get; set; }
		public string UserName { get; set; }
		public DateTime InsertDate { get; set; }
		public string OrderStatus { get; set; }
		public string PaymentMode { get; set; }
		public DateTime PaymentDate { get; set; }
		public string ReferenceID { get; set; }
		public decimal Commission { get; set; }
		public decimal Donation { get; set; }
		public string OrderVariation { get; set; }
		public int currencyid { get; set; }
		public string LastOrderStatus { get; set; }

	
	}
	public class Order_Detail
	{
		public int OrderDetailId { get; set; }
		public Guid OrderGUID { get; set; }
		public decimal DeliveryFees { get; set; }
		public decimal TotalOrderAmount { get; set; }

	
	}
	public class Order_Disbursement
	{
		public int OrderEarningId { get; set; }
		public int OrderId { get; set; }
		public decimal Amount { get; set; }
		public DateTime DisburseDate { get; set; }
		public string DisbursementMode { get; set; }
		public string DisbursementId { get; set; }
		public string InsertBy { get; set; }

	
	}
	public class Order_Master
	{
		public Guid OrderGUID { get; set; }
		public DateTime InsertDate { get; set; }
		public string OrderKeyStatus { get; set; }

	}
	public class Order_Shipping
	{
		public int ShippingId { get; set; }
		public Guid OrderGUID { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Address { get; set; }
		public string Street { get; set; }
		public string City { get; set; }
		public string Zipcode { get; set; }
		public string Phone { get; set; }
		public DateTime InsertDate { get; set; }
		public string UserName { get; set; }
		public string Email { get; set; }
		public string Contactnumber { get; set; }

		
	}
	public class Order_Status
	{
		public int OrderStatusId { get; set; }
		public int OrderId { get; set; }
		public string OrderStatus { get; set; }
		public DateTime StatusDate { get; set; }
		public string Remarks { get; set; }
		public string Insertby { get; set; }

		
	}
	public class Order_Variation
	{
		public int OrderVariationId { get; set; }
		public Guid OrderGUID { get; set; }
		public int ProductSpecificationId { get; set; }

	
	}
	public class Product_Attribute
	{
		public int ProductAttributeID { get; set; }
		public Guid ProductGUID { get; set; }
		public int AttributeId { get; set; }
		public DateTime InsertDate { get; set; }
		public string UserName { get; set; }

		
	}
	public class myorder
    {
		public string orderid { get; set; }
		public string OrderGUID { get; set; }
		public string orderdeliverystatus { get; set; }
		//public string orderdeliverystatusdate { get; set; }
		public decimal totalPrice { get; set; }
		public DateTime orderdate { get; set; }
		public bool CanCancel { get; set; }
		public bool CanReturn { get; set; }
		public string RefundInfo { get; set; }
		public IList<myorderproduct> GetMyorderproducts { get; set; }

	}
	public class myorderproduct
    {
		public int productid { get; set; }
		public string productname { get; set; }
		public string productname_Hindi { get; set; }
		public decimal price { get; set; }
		public int qty { get; set; }
		public int SelectedId { get; set; }
		public string ProductGUID { get; set; }
		public IList<Product_Price_New> product_Price_s { get; set; }
		//public decimal deliveryfee { get; set; }

	}
	public class DeliveryCharge
    {
		public string pincode { get; set; }
		public decimal charge { get; set; }
		public int status { get; set; }
    }
	public class DeliverySchedule
	{
		public string scheduledate { get; set; }
		public string Firsttslot { get; set; }
		public string Secondslot { get; set; }
		public string Thirdtslot { get; set; }
		public string Fourthslot { get; set; }
		public string Fifthslot { get; set; }
	}
	public class ManageCoupan
	{
		public DateTime Startdate { get; set; }
		public DateTime Enddate { get; set; }
		public string Code { get; set; }
		public decimal Value { get; set; }
		public int No_Of_Uses { get; set; }
		public string CodeType { get; set; }
		public int status { get; set; }
		public decimal MinOrder { get; set; }
		public decimal MaxDiscount { get; set; }
	
	}
	public class Product_Basic
	{
		public int ProductId { get; set; }
		public Guid ProductGUID { get; set; }
		public string ProductName { get; set; }
		public string URLPath { get; set; }
		public string ShortDescription { get; set; }
		public string Description { get; set; }
		public string SKU { get; set; }
		public int QTY { get; set; }
		public DateTime ProductStartDate { get; set; }
		public DateTime ProductEndDate { get; set; }
		public bool IsPublished { get; set; }
		public DateTime InsertDate { get; set; }
		public DateTime ModifiedDate { get; set; }
		public int ProfileId { get; set; }
		public string CoverImage { get; set; }
		public decimal weight { get; set; }
		public decimal length { get; set; }
		public decimal width { get; set; }
		public decimal height { get; set; }

	
	}
	public class Product_Category
	{
		public int ProductCategoryId { get; set; }
		public Guid ProductGUID { get; set; }
		public int Category_Id { get; set; }
		public int MainCat_Id { get; set; }
		public DateTime InsertDate { get; set; }
		public string UserName { get; set; }

		
	}
	public class Product_Discount
	{
		public int DiscountId { get; set; }
		public string DiscountType { get; set; }
		public decimal DiscountOffer { get; set; }
		public DateTime DiscountStartDate { get; set; }
		public DateTime DiscountEndDate { get; set; }
		public string ModuleType { get; set; }
		public string ModuleID { get; set; }
		public DateTime InsertDate { get; set; }
		public bool IsActive { get; set; }

	
	}
	public class Product_Images
	{
		public int ProductImagesId { get; set; }
		public Guid ProductGUID { get; set; }
		public string image {get; set;}
	    public string AltText { get; set; }
	    public string Title { get; set; }
	    public int Displayorder { get; set; }
	    public DateTime InsertDate { get; set; }
	    public string UserName { get; set; }

}

	public class Product_Inventory
	{
		public int ProductInventoryId { get; set; }
		public Guid ProductGUID { get; set; }
		public int Inventory { get; set; }
		public DateTime InsertDate { get; set; }

		
	}
	public class Product_Price
	{
		public int ProductPriceId { get; set; }
		public Guid ProductGUID { get; set; }
		public int CurrencyId { get; set; }
		public decimal Price { get; set; }
		public decimal OldPrice { get; set; }
		public bool DisableBuyButton { get; set; }
		public bool TaxExempt { get; set; }
		public decimal DeliveryFees { get; set; }
		public string UnitName { get; set; }

	
	}
	public class Product_Specification
	{
		public int ProductSpecificationId { get; set; }
		public Guid ProductGUID { get; set; }
		public int SpecificationId { get; set; }
		public string ControlType { get; set; }
		public decimal Price { get; set; }
		public string image {get;set;}
	   public DateTime Insertdate { get; set; }
	   public string UserName { get; set; }

	
}
	public class Product_Status
	{
		public int ProductStatusId { get; set; }
		public Guid ProductGUID { get; set; }
		public int StatusId { get; set; }
		public DateTime InsertDate { get; set; }
		public string UserName { get; set; }

	
	}
	public class Review
	{
		
		public int Star { get; set; }
		public string Comments { get; set; }

		public string UserName { get; set; }
		public DateTime InsertDate { get; set; }

	
	}
	public class Product_Tags
	{
		public int ProductTagsId { get; set; }
		public Guid ProductGUID { get; set; }
		public string ProductTags { get; set; }
		public DateTime InsertDate { get; set; }
		public string UserName { get; set; }

	}
	public class Users
	{
		public int UserId { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }
		public string Email { get; set; }
		public DateTime CreatedDate { get; set; }
		public DateTime LastLoginDate { get; set; }
		public Guid GUID { get; set; }

		
	}
	public class Slider
    {
		public int Aid { get; set; }
		public string Image { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string Status { get; set; }
		public string Placement { get; set; }

	}
	public class InitiatPayment
	{
		
		public string order_id { get; set; }
	
		public string access_code { get; set; }
		public string enc_val { get; set; }

	}
	public class Users_Profile
	{
		
		public string UserName { get; set; }
	
		public DateTime InsertDate { get; set; }
	
		public string Status { get; set; }
		
		public string Name { get; set; }
		
		public string CoverImage { get; set; }
		public string ContactNumber { get; set; }
		public string Country { get; set; }
		public string City { get; set; }
		public string Pincode { get; set; }
		public string State { get; set; }
		public string Address { get; set; }
	

		
	}
	public class UserActivation
	{
		public int UserId { get; set; }
		public Guid ActivationCode { get; set; }

	}
	public class Ads_Detail
	{
		public int AdId { get; set; }
		public int AdsPlacementId { get; set; }
		public int AdsPageId { get; set; }
		public byte[] image {get;set;}
	public string Description { get; set; }
	public DateTime StartDate { get; set; }
	public DateTime EndDate { get; set; }
	public string Status { get; set; }
	public string UserName { get; set; }
	public DateTime InsertDate { get; set; }
	public DateTime ModifiedDate { get; set; }

	
}

	public class SelectedItem
	{
		public int SelectedSpecificationId { get; set; }
		public int selectedQty { get; set; }
		

	}
	public partial class f_getproducts
	{
		public string image { get; set; }
		public int ProductId { get; set; }
		public Nullable<System.Guid> ProductGUID { get; set; }
		public string ProductName { get; set; }
		public string ProductName_Hindi { get; set; }
		public string URLPath { get; set; }
		public string ShortDescription { get; set; }
		public string Description { get; set; }
		public string SKU { get; set; }
		public Nullable<System.DateTime> ProductStartDate { get; set; }
		public Nullable<System.DateTime> ProductEndDate { get; set; }
		public Nullable<bool> IsPublished { get; set; }
		public Nullable<System.DateTime> InsertDate { get; set; }
		public Nullable<System.DateTime> ModifiedDate { get; set; }
		public Nullable<int> ProfileId { get; set; }
		public Nullable<int> Category_Id { get; set; }
		public string category_name { get; set; }
		public string categoryurlpath { get; set; }
		public Nullable<decimal> Price { get; set; }
		public Nullable<decimal> OldPrice { get; set; }
		public string maincaturlpath { get; set; }
		public Nullable<int> maincatid { get; set; }
		public string deals { get; set; }
		public string badgestatus { get; set; }
		public string CurrencyName { get; set; }
		public string shopname { get; set; }
		public string ShopURLPath { get; set; }
		public string logo { get; set; }
		public string brands { get; set; }
		public string brandsurlpath { get; set; }
		public int brandid { get; set; }
		public string status { get; set; }
		public Nullable<int> totalpick { get; set; }
	}
	public partial class f_order_detail
	{
		public int id { get; set; }
		public Nullable<System.Guid> OrderGUID { get; set; }
		public string orderid { get; set; }
		public Nullable<decimal> totalPrice { get; set; }
		public string orderdate { get; set; }
		public string ProductName { get; set; }
		public string image { get; set; }
		public Nullable<int> QTY { get; set; }
		public Nullable<decimal> Price { get; set; }
		public Nullable<decimal> Tax { get; set; }
		public Nullable<decimal> VAT { get; set; }
		public Nullable<decimal> DeliveryFees { get; set; }
		public Nullable<System.DateTime> InsertDate { get; set; }
		public string OrderStatus { get; set; }
		public string Comments { get; set; }
		public int ProductId { get; set; }
		public string orderdeliverystatus { get; set; }
		public string orderdeliverystatusdate { get; set; }
		public string PaymentMode { get; set; }
		public Nullable<System.DateTime> PaymentDate { get; set; }
		public string ReferenceID { get; set; }
		public Nullable<decimal> Commission { get; set; }
		public Nullable<decimal> Donation { get; set; }
		public string OrderVariation { get; set; }
		public string CurrencyName { get; set; }
	}
	public class Product_Price_New
    {
		public int ProductSpecificationId { get; set; }
		public string Specification { get; set; }
		public int price { get; set; }
	}
	public partial class f_getproducts_By_ProductId
	{
		public string image { get; set; }
		public int ProductId { get; set; }

		public string ProductName { get; set; }
		public string ProductName_Hindi { get; set; }
		public IList<Product_Price_New> product_Price_s { get; set; }
		public IList<SelectedItem> selectedItems { get; set; }
		public string URLPath { get; set; }
		public string ShortDescription { get; set; }
		public string Description { get; set; }

		public Nullable<System.DateTime> ProductStartDate { get; set; }
		public Nullable<System.DateTime> ProductEndDate { get; set; }
		public Nullable<bool> IsPublished { get; set; }
		public string ProductGUID { get; set; }
		public Nullable<int> Category_Id { get; set; }
		
		
		public Nullable<decimal> Price { get; set; }
		public Nullable<decimal> OldPrice { get; set; }
	
		public Nullable<int> maincatid { get; set; }
	
		public string status { get; set; }
		public Nullable<int> totalpick { get; set; }
	}
	public partial class cartlist
	{
		public int orderid { get; set; }
		public int SelectSpecificationId { get; set; }

		public string orderGUID { get; set; }
		public string image { get; set; }
		public int ProductId { get; set; }
		public string ProductGUID { get; set; }
		public string ProductName { get; set; }
		public string ProductName_Hindi { get; set; }
		public Nullable<decimal> Price { get; set; }
		public Nullable<int> Qty { get; set; }			
		public IList<Product_Price_New> product_Price_s { get; set; }
		
	}

}