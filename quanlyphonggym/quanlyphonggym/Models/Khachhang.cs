using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace quanlyphonggym.Models
{
    public class Khachhang
    {
            [Key]        
            public int Id { get; set; }

            [Required]
            public string Ten { get; set; }

            [Required]
            public string DienThoai { get; set; }

            public string DichVu { get; set; }

            [Required]
            public DateTime? NgayBatDau { get; set; }

            [Required]
            public DateTime? NgayHetHan { get; set; }

            [Required]
            public string TrangThai { get; set; }

        // Thuộc tính tính toán: số ngày còn lại
        [NotMapped]
        public int ConLai
        {
            get
            {
                if (NgayHetHan.HasValue)
                {
                    var today = DateTime.Now.Date;
                    var remaining = (NgayHetHan.Value.Date - today).Days;
                    return remaining > 0 ? remaining : 0;
                }
                return 0;
            }
        }

        // Override trạng thái dựa trên số ngày còn lại
        [NotMapped]
        public string TrangThaiThucTe
        {
            get
            {
                return ConLai > 0 ? TrangThai : "Không hoạt động";
            }
        }
    }
}