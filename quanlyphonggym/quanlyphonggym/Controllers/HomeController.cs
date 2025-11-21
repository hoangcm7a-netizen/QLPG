using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace quanlyphonggym.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Dự án dùng để quản lý thông tin khách hàng tại phòng gym.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Có vấn đề gì các bạn vui lòng liên hệ chúng tôi!";

            return View();
        }
    }
}