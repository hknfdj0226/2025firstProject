using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication1.Models
{
    public class Customer
    {
        [Required(ErrorMessage = "必填欄位")]
        public string CustomersID { get; set; }

        [Required(ErrorMessage = "必填欄位")]
        public string CustomersPass { get; set; }

        [Required(ErrorMessage = "必填欄位")]
        public string CustomersName { get; set; }

        [Required(ErrorMessage = "電子郵件是必填欄位")]
        [EmailAddress(ErrorMessage = "請輸入有效的電子郵件地址")]
        //[RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,6}$", ErrorMessage = "請輸入有效的電子郵件格式")]
        public string Email { get; set; }

        [Required(ErrorMessage = "電話號碼是必填欄位")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "電話號碼必須是10位數字")]
        //[RegularExpression(@"^\d{10}$", ErrorMessage = "電話號碼必須是10位數字 EX:0224691234/0912345678")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "必填欄位")]
        public string Address { get; set; }

        [Required(ErrorMessage = "密碼為必填項")]
        [DataType(DataType.Password)]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "密碼長度必須介於 6 到 50 個字元之間")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "新密碼與確認密碼不一致")]
        public string ConfirmPassword { get; set; }
    }

}
