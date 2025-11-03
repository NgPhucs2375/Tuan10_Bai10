using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tuan10_Bai10.Models;

namespace Tuan10_Bai10.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        DB db = new DB();
        // GET: SanPham
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string TenKH, string Password)
        {

            KhachHang kh = db.KhachHangs.FirstOrDefault(k => k.TenKH == TenKH && k.Password == Password);
            if (kh != null)
            {
                Session["kh"] = kh;
                ViewBag.TT = "Đăng nhập thành công !";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.TT = "Đăng nhập thất bại vui lòng đăng nhập lại !";

                return RedirectToAction("Login", "Login");
            }
        }
          public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}