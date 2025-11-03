using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tuan10_Bai10.Models;

namespace Tuan10_Bai10.Controllers
{
    public class SanPhamController : Controller
    {
        DB db = new DB();
        public ActionResult ListSP()
        {

            var sanphams = db.SanPhams.Take(15).ToList();
            return View(sanphams);
        }

        public ActionResult Bag(int id)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null)
                return HttpNotFound();

            var gioHang = Session["GioHang"] as List<GioHangItem>;
            if (gioHang == null)
            {
                gioHang = new List<GioHangItem>();
            }

            var existing = gioHang.FirstOrDefault(x => x.MaSP == id);
            if (existing != null)
            {
                existing.SoLuong++;
            }
            else
            {
                gioHang.Add(new GioHangItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    DonGia = sp.DonGia?? 0,
                    HinhAnh = sp.HinhAnh,
                    SoLuong = 1
                });
            }

            Session["GioHang"] = gioHang;
            Session["TongSoLuong"] = gioHang.Sum(x => x.SoLuong);

            return RedirectToAction("ListSP");
        }

        public ActionResult GioHang()
        {
            var gioHang = Session["GioHang"] as List<GioHangItem> ?? new List<GioHangItem>();
            return View(gioHang);
        }

      
    }
}