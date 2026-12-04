using System;
using System.Collections.Generic;

namespace WebNauAn.Models;

public partial class BinhLuan
{
    public int MaBinhLuan { get; set; }

    public int MaCongThuc { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public string NoiDung { get; set; } = null!;

    public DateTime NgayBinhLuan { get; set; }

    public virtual Congthuc MaCongThucNavigation { get; set; } = null!;

    public virtual TaiKhoan TenDangNhapNavigation { get; set; } = null!;
}
