using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tuan10_Bai10.Models;

namespace Tuan10_Bai10.Controllers
{
    public class RegisterController : Controller
    {
        DB db = new DB();
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(KhachHang khachHang)
        {
            if (ModelState.IsValid)
            {
                var check = db.KhachHangs.FirstOrDefault(k => k.TenKH == khachHang.TenKH);
                if (check == null)
                {
                    db.KhachHangs.Add(khachHang);
                    db.SaveChanges();
                    ViewBag.ThongBao = "Đăng ký thành công!";
                    return RedirectToAction("Login");
                }
                ViewBag.ThongBao = "Tên tài khoản đã tồn tại!";
            }
            return View(khachHang);
        }

      

    }
}