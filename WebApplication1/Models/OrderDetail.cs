namespace WebApplication1.Models
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }    
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }

        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string SellerID { get; set; }
        public string SellerName { get; set; }
        public string SellerEmail { get; set; }
    }
}
