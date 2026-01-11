using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Product
    {
        
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]//指定該欄位為資料庫的自增欄位 (Identity)，在新增資料時不需要手動設定它。
            public int ProductID { get; set; } // 主鍵

            [Required]
            [StringLength(255)]
            public string ProductName { get; set; } // 產品名稱

            [StringLength(1000)]
            public string Description { get; set; } // 描述，可為空

            [Required]
            [Range(0, double.MaxValue)]
            public decimal Price { get; set; } // 價格

            [Required]
            [Range(0, int.MaxValue)]
            public int StockQuantity { get; set; } // 庫存數量

            [Required]
            public string Category { get; set; } // 類別

            [StringLength(255)]
            public string ImageURL { get; set; } // 圖片URL

            [Required]
            [StringLength(50)]
            public string CustomersID { get; set; } // 上傳產品的用戶ID

        [StringLength(255)]
            public string CustomerName { get; set; } // 上傳產品的用戶名稱

    }
}
