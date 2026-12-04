using Microsoft.AspNetCore.Mvc;
using WebNauAn.Models;

namespace WebNauAn.Controllers
{
    public class AccessController : Controller
    {
        WebNauAnContext db = new WebNauAnContext();

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (HttpContext.Session.GetString("TenDangNhap") != null)
            {
                var role = HttpContext.Session.GetString("VaiTro");
                if (role == "Admin")
                    return RedirectToAction("Index", "Admin");
                return RedirectToAction("Index", "Home");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public IActionResult Login(TaiKhoan user, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (string.IsNullOrWhiteSpace(user.TenDangNhap) || string.IsNullOrWhiteSpace(user.MatKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View(user);
            }

            var u = db.TaiKhoans.FirstOrDefault(x =>
                x.TenDangNhap == user.TenDangNhap.Trim() && x.MatKhau == user.MatKhau);

            if (u != null)
            {
                var role = string.IsNullOrWhiteSpace(u.VaiTro)
                    ? (u.TenDangNhap.Equals("admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "User")
                    : u.VaiTro;

                HttpContext.Session.SetString("TenDangNhap", u.TenDangNhap);
                HttpContext.Session.SetString("HoTen", string.IsNullOrWhiteSpace(u.HoTen) ? u.TenDangNhap : u.HoTen);
                HttpContext.Session.SetString("VaiTro", role);

                if (role == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View(user);
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            if (HttpContext.Session.GetString("TenDangNhap") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public IActionResult Register(TaiKhoan user, string? xacNhanMatKhau, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(user.TenDangNhap) || string.IsNullOrWhiteSpace(user.MatKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View(user);
            }

            var username = user.TenDangNhap.Trim();
            if (username.Length < 3 || username.Length > 50)
            {
                ViewBag.Error = "Tên đăng nhập phải từ 3 đến 50 ký tự.";
                return View(user);
            }

            if (user.MatKhau != xacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View(user);
            }

            if (db.TaiKhoans.Any(x => x.TenDangNhap == username))
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.";
                return View(user);
            }

            var newAccount = new TaiKhoan
            {
                TenDangNhap = username,
                MatKhau = user.MatKhau,
                HoTen = string.IsNullOrWhiteSpace(user.HoTen) ? username : user.HoTen.Trim(),
                VaiTro = "User"
            };

            try
            {
                DbSchemaHelper.EnsureSchema(db);
                db.TaiKhoans.Add(newAccount);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Không thể lưu tài khoản: " + (ex.InnerException?.Message ?? ex.Message);
                return View(user);
            }

            HttpContext.Session.SetString("TenDangNhap", newAccount.TenDangNhap);
            HttpContext.Session.SetString("HoTen", newAccount.HoTen ?? newAccount.TenDangNhap);
            HttpContext.Session.SetString("VaiTro", "User");

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
