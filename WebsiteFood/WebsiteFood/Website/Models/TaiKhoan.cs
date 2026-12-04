using System;
using System.Collections.Generic;

namespace WebNauAn.Models;

public partial class TaiKhoan
{
    public string TenDangNhap { get; set; } = null!;

    public string? MatKhau { get; set; }

    public string? HoTen { get; set; }

    public string? VaiTro { get; set; }

    public virtual ICollection<BinhLuan> BinhLuans { get; set; } = new List<BinhLuan>();
}
