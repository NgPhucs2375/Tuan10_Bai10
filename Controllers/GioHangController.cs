using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tuan10_Bai10.Models;

namespace Tuan10_Bai10.Controllers
{
    public class GioHangController : Controller
    {
        DB db = new DB();
        public ActionResult XacNhanDonHang()
        {
            var kh = Session["KhachHang"] as KhachHang;
            var gio = Session["GioHang"] as List<GioHangItem>;

            if (kh == null || gio == null || gio.Count == 0)
                return RedirectToAction("Index", "Home");

            ViewBag.KhachHang = kh;
            ViewBag.GioHang = gio;

            return View();
        }
        [HttpPost]
        public ActionResult DongYDatHang()
        {
            var kh = Session["KhachHang"] as KhachHang;
            var gio = Session["GioHang"] as List<GioHangItem>;

            if (kh == null || gio == null || gio.Count == 0)
                return RedirectToAction("Index", "Home");

            // Tạo đơn hàng mới
            var dh = new HoaDon
            {
                MaKH = kh.MaKH,
                NgayHoaDon = DateTime.Now,
                TongTien = gio.Sum(g => g.SoLuong * g.DonGia),
            };
            db.HoaDons.Add(dh);
            db.SaveChanges();

            // Thêm chi tiết
            foreach (var item in gio)
            {
                var ct = new ChiTiet
                {
                    MaHD = dh.MaHD,
                    MaSP = item.MaSP,
                    SoLuong = item.SoLuong
                };
                db.ChiTiets.Add(ct);

                // Giảm tồn kho
                var sach = db.SanPhams.SingleOrDefault(s => s.MaSP == item.MaSP);
                if (sach != null)
                    sach.SoLuongTon -= item.SoLuong;
            }
            db.SaveChanges();

            // Xóa giỏ hàng
            Session["GioHang"] = null;

            TempData["ThongBao"] = "Đặt hàng thành công! Cảm ơn bạn đã mua sách.";
            return RedirectToAction("ThongBaoDatHang");
        }
        public ActionResult ThongBaoDatHang()
        {
            ViewBag.Message = TempData["ThongBao"];
            return View();
        }


    }
}