using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Start()
        {
            return View();
        }

        public IActionResult Index()
        {
            string? customerId = HttpContext.Session.GetString("CustomersID");
            if (customerId == null)
            {
                return RedirectToAction("Login", "Customers");
            }
            return View();
        }

        public IActionResult Menu()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Book()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Logout()
        {
            // 清除 Session
            HttpContext.Session.Clear();
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";


            // 導回登入頁面
            return RedirectToAction("Login", "Customers");
        }

        public IActionResult Index1()
        {
            
            DBmanager dbmanager = new DBmanager();
            List<Customer> customers = dbmanager.getCustomers();
            ViewBag.customers = customers;
            return View();
        }


        [HttpPost]
        public IActionResult addAccount(Customer user)
        {

            DBmanager dbmanager = new DBmanager();
            try
            {
                dbmanager.newCustermer(user);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return RedirectToAction("Index1");
        }
    }
}
