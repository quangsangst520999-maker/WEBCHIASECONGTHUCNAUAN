using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebNauAn.Models;
using X.PagedList;

namespace WebNauAn.Controllers
{
    public class HomeController : Controller
    {
        WebNauAnContext db = new WebNauAnContext();
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        private Dictionary<int, int> GetCommentCounts()
        {
            try
            {
                return db.BinhLuans
                    .GroupBy(b => b.MaCongThuc)
                    .Select(g => new { MaCongThuc = g.Key, Count = g.Count() })
                    .ToDictionary(x => x.MaCongThuc, x => x.Count);
            }
            catch
            {
                return new Dictionary<int, int>();
            }
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 12;
            int pageNumber = page == null || page < 1 ? 1 : page.Value;
            var lstcongthuc = db.Congthucs.AsNoTracking().OrderBy(x => x.MaCongThuc);
            PagedList<Congthuc> lst = new PagedList<Congthuc>(lstcongthuc, pageNumber, pageSize);
            ViewBag.CommentCounts = GetCommentCounts();
            return View(lst);
        }

        public IActionResult searchFood(string? searchText)
        {
            ViewBag.SearchText = searchText;
            ViewBag.CommentCounts = GetCommentCounts();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return View(db.Congthucs.AsNoTracking().OrderBy(x => x.MaCongThuc).ToList());
            }
            var listSearchFood = db.Congthucs
                .AsNoTracking()
                .Where(x => x.TenCongThuc != null && x.TenCongThuc.Contains(searchText))
                .ToList();
            return View(listSearchFood);
        }

        public IActionResult ChiTietCongThuc(int macongthuc)
        {
            ViewBag.macongthuc = macongthuc;
            var congthuc = db.Congthucs.SingleOrDefault(x => x.MaCongThuc == macongthuc);
            if (congthuc == null)
            {
                return NotFound();
            }

            List<BinhLuan> binhLuans;
            try
            {
                binhLuans = db.BinhLuans
                    .Include(b => b.TenDangNhapNavigation)
                    .Where(b => b.MaCongThuc == macongthuc)
                    .OrderByDescending(b => b.NgayBinhLuan)
                    .ToList();
            }
            catch
            {
                binhLuans = new List<BinhLuan>();
            }

            ViewBag.BinhLuans = binhLuans;
            return View(congthuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemBinhLuan(int maCongThuc, string noiDung)
        {
            var tenDangNhap = HttpContext.Session.GetString("TenDangNhap");
            if (string.IsNullOrEmpty(tenDangNhap))
            {
                var returnUrl = Url.Action("ChiTietCongThuc", "Home", new { macongthuc = maCongThuc });
                return RedirectToAction("Login", "Access", new { returnUrl });
            }

            if (string.IsNullOrWhiteSpace(noiDung))
            {
                TempData["CommentError"] = "Vui lòng nhập nội dung bình luận.";
                return Redirect(Url.Action("ChiTietCongThuc", "Home", new { macongthuc = maCongThuc }) + "#binh-luan");
            }

            var binhLuan = new BinhLuan
            {
                MaCongThuc = maCongThuc,
                TenDangNhap = tenDangNhap,
                NoiDung = noiDung.Trim(),
                NgayBinhLuan = DateTime.Now
            };

            db.BinhLuans.Add(binhLuan);
            db.SaveChanges();

            TempData["CommentSuccess"] = "Đã gửi bình luận thành công!";
            return Redirect(Url.Action("ChiTietCongThuc", "Home", new { macongthuc = maCongThuc }) + "#binh-luan");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XoaBinhLuan(int maBinhLuan, int maCongThuc)
        {
            var tenDangNhap = HttpContext.Session.GetString("TenDangNhap");
            var vaiTro = HttpContext.Session.GetString("VaiTro");
            if (string.IsNullOrEmpty(tenDangNhap))
            {
                return RedirectToAction("Login", "Access");
            }

            var binhLuan = db.BinhLuans.FirstOrDefault(b => b.MaBinhLuan == maBinhLuan);
            if (binhLuan != null && (binhLuan.TenDangNhap == tenDangNhap || vaiTro == "Admin"))
            {
                db.BinhLuans.Remove(binhLuan);
                db.SaveChanges();
            }

            return Redirect(Url.Action("ChiTietCongThuc", "Home", new { macongthuc = maCongThuc }) + "#binh-luan");
        }

        public IActionResult CongThucTheoLoaiMonAn(int maloaimonan, int? page)
        {
            int pageSize = 9;
            int pageNumber = page == null || page < 1 ? 1 : page.Value;
            ViewBag.MaLoaiMonAn = maloaimonan;
            ViewBag.CommentCounts = GetCommentCounts();

            var lstsanpham = (from a in db.Loaimonans
                              join b in db.CongthucLoaimonans on a.MaLoaiMonAn equals b.MaLoaiMonAn
                              join c in db.Congthucs on b.MaCongThuc equals c.MaCongThuc
                              select new congthucLoaimonan
                              {
                                  MaLoaiMonAn = a.MaLoaiMonAn,
                                  MaCongThuc = c.MaCongThuc,
                                  TenCongThuc = c.TenCongThuc,
                                  TacGia = c.TacGia,
                                  Anh = c.Anh,
                                  TongThoiGianNau = c.TongThoiGianNau,
                                  PhucVu = c.PhucVu
                              }).Where(x => x.MaLoaiMonAn == maloaimonan);
            PagedList<congthucLoaimonan> lst = new PagedList<congthucLoaimonan>(lstsanpham, pageNumber, pageSize);
            return View(lst);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

public class congthucLoaimonan
{
    public int MaCongThuc { get; set; }
    public int MaLoaiMonAn { get; set; }
    public string? TenCongThuc { get; set; }
    public string? TacGia { get; set; }
    public string? Anh { get; set; }
    public int? TongThoiGianNau { get; set; }
    public int? PhucVu { get; set; }
}
