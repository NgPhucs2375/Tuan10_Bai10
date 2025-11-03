using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tuan10_Bai10.Models
{
    public class GioHangItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public double DonGia { get; set; }
        public string HinhAnh { get; set; }
        public int SoLuong { get; set; }

        public double ThanhTien
        {
            get { return DonGia * SoLuong; }
        }
    }
}