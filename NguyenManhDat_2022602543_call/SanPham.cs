using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NguyenManhDat_2022602543_call
{
    internal class SanPham
    {
        [DisplayName("Mã sản phẩm")]
        public int maSP { get; set; }
        [DisplayName("Tên sản phẩm")]

        public string tenSP { get; set; }
        [DisplayName("Thể loại")]

        public string theLoai { get; set; }
        [DisplayName("Đơn giá")]

        public float donGia { get; set; }
    }
}
