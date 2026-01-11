namespace WebApplication1.Models
{
    public class Order
    {
        public int OrderID { get; set; } // 訂單ID (主鍵)
        public string CustomerID { get; set; } // 客戶ID
        public DateTime OrderDate { get; set; } // 訂單日期
        public string ShippingAddress { get; set; } // 運送地址

    }
}
