using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CustomersController : Controller
    {
        //跳轉到登入頁面
        public IActionResult Login()
        {
            return View();
        }

        //從登入頁面裡跳轉到註冊頁面
        public IActionResult CreateAccount()
        {
            return View();
        }

        //登入
        [HttpPost]
        public IActionResult Login(Customer model)
        {
            // 1. 簡易資料驗證
            if (string.IsNullOrEmpty(model.CustomersID) || string.IsNullOrEmpty(model.CustomersPass))
            {
                ModelState.AddModelError("", "請輸入帳號與密碼。");
                return View(model); // 回到登入畫面，顯示錯誤
            }

            // 2. 呼叫你自訂的資料庫邏輯(DBManager) 進行驗證
            DBmanager db = new DBmanager();
            var customer = db.ValidateCustomer(model.CustomersID, model.CustomersPass);
            
            if (customer != null)
            {
                var customerName = db.getCustomerName(customer.CustomersID);

                // 3. 驗證成功後，將使用者資訊保存（Session / Cookie）
                HttpContext.Session.SetString("CustomersID", customer.CustomersID);
                HttpContext.Session.SetString("CustomerName", customerName);



                // 也可存 ID 等其他資訊

                // 4. 導向到登入成功後的主頁或其他頁面
                return RedirectToAction("Index", "Home");
            }
            else
            {
                // 5. 驗證失敗，回到登入畫面並顯示錯誤訊息
                TempData["ErrorMessage"] = "帳號或密碼錯誤。";
                return View(model);
            }
        }

        //註冊
        [HttpPost]
        public IActionResult CreateAccount(Customer user)
        {
            if (string.IsNullOrWhiteSpace(user.CustomersID) || string.IsNullOrWhiteSpace(user.CustomersPass))
            {
                // 驗證失敗，加入錯誤訊息並返回原頁面
              
                return View(user); // 將使用者輸入的資料返回到原頁面
            }

            //if (!ModelState.IsValid)
            //{
                // 如果模型驗證屬性失敗 (例如 Email 格式錯誤)，直接返回頁面
            //    TempData["ErrorMessage"] = "輸入資料格式有誤，請檢查！";
             //   return View(user);
            //}
            DBmanager dbmanager = new DBmanager();
            try
            {
                dbmanager.newCustermer(user);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                TempData["ErrorMessage"] = "新增帳號失敗，請稍後再試！";
                return View(user);
            }
            TempData["SuccessMessage"] = "帳號新增成功，請登入！";
            TempData["IsFromRegistration"] = true;// 標記是從註冊頁面跳轉過去的
            return RedirectToAction("Login");
        }

        //使用者資料頁面
        public IActionResult AccountData()
        {
            string customerId = HttpContext.Session.GetString("CustomersID");
            DBmanager db = new DBmanager();
            var allCustomers = db.getCustomers();
            var customer = allCustomers.FirstOrDefault(c => c.CustomersID == customerId);
            if (customer == null)
            {
                TempData["ErrorMessage"] = "使用者資料不存在，請重新登入。";
                return RedirectToAction("Login", "Account");
            }
            return View(customer);
        }

        //使用者修改頁面
        public IActionResult ChangeAccountData()
        {
            string customerId = HttpContext.Session.GetString("CustomersID");
            DBmanager db = new DBmanager();
            var allCustomers = db.getCustomers();
            var customer = allCustomers.FirstOrDefault(c => c.CustomersID == customerId);
            if (customer == null)
            {
                TempData["ErrorMessage"] = "使用者資料不存在，請重新登入。";
                return RedirectToAction("Login", "Account");
            }
            return View(customer);
        }
        //有修改後回頁面
        [HttpPost]
        public IActionResult ChangeAccountData(Customer model)
        {
            //string customerId = HttpContext.Session.GetString("CustomersID");
            // 確保資料模型的 ID 與當前登入的 ID 一致
            //model.CustomersID = customerId;
            //還要修改
            //if (!ModelState.IsValid)
            //{
            //    TempData["ErrorMessage"] = "輸入資料格式有誤，請檢查！";
            //    return View(model);
            //}

            DBmanager db = new DBmanager();
            try
            {
                db.UpdateCustomer(model);
                TempData["SuccessMessage"] = "資料修改成功！";

                HttpContext.Session.SetString("CustomerName", model.CustomersName);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                TempData["ErrorMessage"] = "資料修改失敗，請稍後再試！";
            }

            return RedirectToAction("AccountData");
        }

        //修改密碼
        public IActionResult ChangePassword()
        {
            
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {

            string? customerId = HttpContext.Session.GetString("CustomersID");

            DBmanager db = new DBmanager();

            // 驗證目前密碼
            var customer = db.getCustomers().FirstOrDefault(c => c.CustomersID == customerId);
            if (customer == null || customer.CustomersPass != currentPassword)
            {
                TempData["ErrorMessage"] = "目前密碼不正確，請重新輸入！";
                return View();
            }

            // 驗證新密碼和確認密碼是否一致
            if (newPassword != confirmPassword)
            {
                TempData["ErrorMessage"] = "新密碼與確認密碼不一致，請重新輸入！";
                return View();
            }

            try
            {
                // 更新密碼
                db.UpdatePassword(customerId, newPassword);
                HttpContext.Session.Clear();
                TempData["SuccessMessage"] = "密碼更新成功！";
                return RedirectToAction("Login");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                TempData["ErrorMessage"] = "密碼更新失敗，請稍後再試！";
                return View();
            }
        }




    }
}
