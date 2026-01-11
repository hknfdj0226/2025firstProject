namespace WebApplication1.Models
{
    public class BuyerOfMyProduct
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }     // 如果需要購買數量，可加
        public DateTime OrderDate { get; set; } // 如果想抓訂單時間，可加

        // 買家資訊
        public string BuyerID { get; set; }
        public string BuyerName { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerEmail { get; set; }
    }
}
