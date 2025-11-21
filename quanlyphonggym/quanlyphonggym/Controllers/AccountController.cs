using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace quanlyphonggym.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            // Đăng nhập giả lập (có thể dùng DB sau)
            if (username == "admin" && password == "123456")
            {
                Session["User"] = username;
                return RedirectToAction("Index", "KhachHang");
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }
        [HttpPost]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }
        public ActionResult profile()
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.Username = Session["User"].ToString();
            return View();
        }

    }
}