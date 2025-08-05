using System.Web.Mvc;

namespace MVC_Inventory_Clean.Controllers
{
    public class AccountController : Controller
    {
        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            if (username == "Rutuja" && password == "123")
            {
                Session["user"] = username;
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Message = "Invalid login";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
