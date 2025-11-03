namespace Tuan10_Bai10.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SanPham")]
    public partial class SanPham
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SanPham()
        {
            ChiTiets = new HashSet<ChiTiet>();
        }

        [Key]
        public int MaSP { get; set; }

        [StringLength(30)]
        public string TenSP { get; set; }

        public double? DonGia { get; set; }

        [StringLength(30)]
        public string HinhAnh { get; set; }

        [StringLength(100)]
        public string MoTa { get; set; }

        public int? SoLuongTon { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTiet> ChiTiets { get; set; }
    }
}
