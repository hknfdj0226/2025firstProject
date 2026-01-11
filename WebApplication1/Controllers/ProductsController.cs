using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductsController : Controller
    {
        
        public IActionResult Menu()
        {
            DBmanager dbmanager = new DBmanager();
            List<Product> products = dbmanager.getProducts();

            return View(products);
        }
        public IActionResult MyProduct()
        {
            string customersID = HttpContext.Session.GetString("CustomersID");
            if (string.IsNullOrEmpty(customersID))
            {
                // 如果未登入，跳轉到登入頁面
                return RedirectToAction("Login", "Account");
            }

            DBmanager dbmanager = new DBmanager();
            // 獲取所有商品
            List<Product> allProducts = dbmanager.getProducts();

            // 過濾當前用戶的商品
            List<Product> myProducts = allProducts.Where(p => p.CustomersID == customersID).ToList();

            var categoryMapping = new Dictionary<string, string>
                {
                    { "meat", "肉類" },
                    { "seafood", "海鮮" },
                    { "vegetables", "蔬菜" },
                    { "other", "其他" }
                };
            foreach (var product in myProducts)
            {
                if (categoryMapping.ContainsKey(product.Category))
                {
                    product.Category = categoryMapping[product.Category];
                }
            }

            return View(myProducts);
        }

        //新增產品
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
       
        public IActionResult AddProduct(Product product, IFormFile ImageFile)
        {
            string customersID = HttpContext.Session.GetString("CustomersID");
            if (string.IsNullOrEmpty(customersID))
            {
                // 未登入，返回錯誤或跳轉到登入頁面
                return RedirectToAction("Login", "Account");
            }
            product.CustomersID = customersID;
            // 確認是否有上傳文件
            if (ImageFile != null && ImageFile.Length > 0)
            {
                // 獲取文件名
                string fileName = Path.GetFileName(ImageFile.FileName);

                // 保存路徑
                string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                // 保存文件到指定路徑
                using (var stream = new FileStream(uploadPath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                // 設置 ImageURL 為保存的路徑
                product.ImageURL = $"/images/{fileName}";
            }
            else
            {
                // 如果未上傳圖片，可以設置默認圖片或返回錯誤
                product.ImageURL = "/images/favicon.png";
            }

            // 儲存商品到資料庫
            DBmanager dbmanager = new DBmanager();
            dbmanager.AddProduct(product);

            return RedirectToAction("MyProduct", "Products");
        }
        //刪除產品
        [HttpPost]
        public IActionResult DeleteProduct(int productId)
        {
            DBmanager dbmanager = new DBmanager();
            dbmanager.DeleteProduct(productId);

            // 刪除後重新導向到商品列表頁面
            return RedirectToAction("MyProduct");
        }
        //進入編輯商品
        public IActionResult EditProduct(int id)
        {
            // 假設已經有 MyProduct 頁面中取得的商品清單
            string customersID = HttpContext.Session.GetString("CustomersID");
            DBmanager dbmanager = new DBmanager();
            List<Product> allProducts = dbmanager.getProducts();

            // 根據 ProductID 找到對應的商品
            Product product = allProducts.FirstOrDefault(p => p.ProductID == id && p.CustomersID == customersID);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        //編輯商品
        [HttpPost]
        public IActionResult EditProduct(Product product, IFormFile? imageFile)
        {
            //if (!ModelState.IsValid)
            //{
            //  return View(product);
            //}

            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = Path.GetFileName(imageFile.FileName);
                string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using (var stream = new FileStream(uploadPath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }
                product.ImageURL = $"/images/{fileName}";
            }
            

            DBmanager dbmanager = new DBmanager();
            dbmanager.UpdateProduct(product);
            TempData["SuccessMessage"] = "商品更新成功！";

            return RedirectToAction("MyProduct", "Products");
        }

        //進入購物車
        public ActionResult MyCar()
        {
            var carJson = HttpContext.Session.GetString("Car");
            var car = carJson == null ? new List<Product>() : JsonConvert.DeserializeObject<List<Product>>(carJson);
            return View(car);
        }

        //加入購物車
        public IActionResult AddToCar(int productId) 
        {
            DBmanager db = new DBmanager();
            //  DB 撈取商品資訊
            var product = db.getProducts().FirstOrDefault(p => p.ProductID == productId);
            if (product == null)
            {
                return RedirectToAction("Menu");
            }

            // 從 Session 中取出購物車
            var carJson = HttpContext.Session.GetString("Car");
            var car = string.IsNullOrEmpty(carJson)
            ? new List<Product>()
            : JsonConvert.DeserializeObject<List<Product>>(carJson);

            // 檢查購物車是否已有該商品
            var existingItem = car.FirstOrDefault(p => p.ProductID == product.ProductID);
            if (existingItem != null)
            {
                
            }
            else
            {
                // 如果沒有，新增商品到購物車
                car.Add(new Product
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    StockQuantity = 1
                });
            }

            HttpContext.Session.SetString("Car", JsonConvert.SerializeObject(car));

            return RedirectToAction("Menu");
        }
        //移除購物車商品
        public IActionResult RemoveFromCar(int productId)
        {
            
            var carJson = HttpContext.Session.GetString("Car");
            if (string.IsNullOrEmpty(carJson))
            {
                
                return RedirectToAction("MyCar");
            }

            var car = JsonConvert.DeserializeObject<List<Product>>(carJson);

            var productToRemove = car.FirstOrDefault(p => p.ProductID == productId);
            if (productToRemove != null)
            {
                
                car.Remove(productToRemove);

                
                HttpContext.Session.SetString("Car", JsonConvert.SerializeObject(car));
            }

            
            return RedirectToAction("MyCar");
        }
        //顯示結帳確認的頁面
        [HttpGet]
        public IActionResult Checkout()
        {
            // 取出購物車 (Session: "Car")
            var carJson = HttpContext.Session.GetString("Car");
            if (string.IsNullOrEmpty(carJson))
            {
                return RedirectToAction("MyCar"); // 沒有購物車，回購物車頁
            }
            var car = JsonConvert.DeserializeObject<List<Product>>(carJson);
            if (!car.Any())
            {
                return RedirectToAction("MyCar"); // 也沒商品
            }

            //確保已登入
            var cid = HttpContext.Session.GetString("CustomersID");
            if (string.IsNullOrEmpty(cid))
            {
                // 沒登入或 Session 遺失
                return RedirectToAction("Login", "Account");
            }

            
            return View(car);
        }

        //最後確認結帳
        [HttpPost]
        public IActionResult ConfirmCheckout(string shippingAddress)
        {
            // 1. 從 Session 取出購物車
            var carJson = HttpContext.Session.GetString("Car");
            if (string.IsNullOrEmpty(carJson))
            {
                // 沒有購物車資料，導回購物車頁
                return RedirectToAction("MyCar");
            }
            var car = JsonConvert.DeserializeObject<List<Product>>(carJson);
            if (!car.Any())
            {
                return RedirectToAction("MyCar");
            }

            // 2. 從 Session 取得當前使用者ID (已登入)
            
            var currentCid = HttpContext.Session.GetString("CustomersID");
            if (string.IsNullOrEmpty(currentCid))
            {
                // 如果抓不到，可能 Session 遺失或沒登入，請先登入
                return RedirectToAction("Login", "Account");
            }

            // 3. 建立 Order 物件
            var order = new Order
            {
                CustomerID = currentCid,
                OrderDate = DateTime.Now,
                ShippingAddress = shippingAddress
            };

            // 4. 插入 DB → 拿到新產生的 OrderID
            DBmanager db = new DBmanager();
            int newOrderId = db.CreateOrder(order);

            // 5. 逐筆插入 OrderDetail
            foreach (var item in car)
            {
                decimal subTotal = item.Price * item.StockQuantity; // 小計(單價×數量)

                var detail = new OrderDetail
                {
                    OrderID = newOrderId,
                    ProductID = item.ProductID,
                    Quantity = item.StockQuantity,
                    TotalAmount = subTotal
                };

                db.CreateOrderDetail(detail);

            }

            // 6. 清空購物車 Session
            HttpContext.Session.Remove("Car");

            // 7. 導到結帳成功頁 (把 OrderID 帶過去)
            return RedirectToAction("CheckoutSuccess", new { orderId = newOrderId });
        }

        // 結帳成功
        public IActionResult CheckoutSuccess(int orderId)
        {
            ViewBag.OrderID = orderId;
            return View();
        }

        //訂單列表
        public IActionResult MyOrders()
        {
            string customerID = HttpContext.Session.GetString("CustomersID");
            if (string.IsNullOrEmpty(customerID))
            {
                return RedirectToAction("Login", "Customers");
            }

            DBmanager db = new DBmanager();
            List<Order> orders = db.GetOrdersByCustomerID(customerID);

            return View(orders);
        }

        //查詢訂單明細
        public IActionResult OrderDetails(int orderID)
        {
            DBmanager db = new DBmanager();
            List<OrderDetail> details = db.GetOrderDetailsByOrderID(orderID);

            return View(details);
        }
        //查詢誰購買了我的商品
        public IActionResult OrdersOfMyProducts()
        {
            string sellerID = HttpContext.Session.GetString("CustomersID");
            if (string.IsNullOrEmpty(sellerID))
            {
                return RedirectToAction("Login", "Account");
            }
            DBmanager db = new DBmanager();
            var buyers = db.GetBuyersOfMyProducts(sellerID);

            return View(buyers);
        }

        
    }
}
