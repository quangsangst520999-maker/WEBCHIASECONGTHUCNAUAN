using Microsoft.EntityFrameworkCore;

namespace WebNauAn.Models
{
    public static class DbSchemaHelper
    {
        private static bool _initialized = false;
        private static readonly object _lock = new object();

        public static void EnsureSchema(WebNauAnContext db)
        {
            if (_initialized) return;
            lock (_lock)
            {
                if (_initialized) return;

                db.Database.ExecuteSqlRaw(@"
                    IF COL_LENGTH('TaiKhoan', 'HoTen') IS NULL
                        ALTER TABLE [dbo].[TaiKhoan] ADD [HoTen] NVARCHAR(100) NULL;");

                db.Database.ExecuteSqlRaw(@"
                    IF COL_LENGTH('TaiKhoan', 'VaiTro') IS NULL
                        ALTER TABLE [dbo].[TaiKhoan] ADD [VaiTro] NVARCHAR(20) NULL;");

                db.Database.ExecuteSqlRaw(@"
                    UPDATE [dbo].[TaiKhoan] SET [VaiTro] = N'Admin'
                    WHERE [TenDangNhap] = N'admin' AND [VaiTro] IS NULL;");

                db.Database.ExecuteSqlRaw(@"
                    IF OBJECT_ID('dbo.BINHLUAN', 'U') IS NULL
                    CREATE TABLE [dbo].[BINHLUAN](
                        [MaBinhLuan] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [MaCongThuc] INT NOT NULL,
                        [TenDangNhap] NVARCHAR(50) NOT NULL,
                        [NoiDung] NVARCHAR(1000) NOT NULL,
                        [NgayBinhLuan] DATETIME NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT [FK_BINHLUAN_CONGTHUC] FOREIGN KEY ([MaCongThuc]) REFERENCES [dbo].[CONGTHUC]([MaCongThuc]),
                        CONSTRAINT [FK_BINHLUAN_TAIKHOAN] FOREIGN KEY ([TenDangNhap]) REFERENCES [dbo].[TaiKhoan]([TenDangNhap])
                    );");

                SeedSampleComments(db);

                _initialized = true;
            }
        }

        private static void SeedSampleComments(WebNauAnContext db)
        {
            if (db.BinhLuans.Any()) return;

            var recipeIds = db.Congthucs.OrderBy(c => c.MaCongThuc).Select(c => c.MaCongThuc).ToList();
            if (!recipeIds.Any()) return;

            var sampleUsers = new List<TaiKhoan>
            {
                new TaiKhoan { TenDangNhap = "minhanh", MatKhau = "123456", HoTen = "LuongwQuangSang", VaiTro = "User" },
                new TaiKhoan { TenDangNhap = "hoangnam", MatKhau = "123456", HoTen = "LuongwQuangSang", VaiTro = "User" },
                new TaiKhoan { TenDangNhap = "thutrang", MatKhau = "123456", HoTen = "LuongwQuangSang", VaiTro = "User" },
                new TaiKhoan { TenDangNhap = "quocbao", MatKhau = "123456", HoTen = "LuongwQuangSang", VaiTro = "User" },
                new TaiKhoan { TenDangNhap = "lanhuong", MatKhau = "123456", HoTen = "LuongwQuangSang", VaiTro = "User" }
            };

            foreach (var u in sampleUsers)
            {
                if (!db.TaiKhoans.Any(x => x.TenDangNhap == u.TenDangNhap))
                {
                    db.TaiKhoans.Add(u);
                }
            }
            db.SaveChanges();

            var sampleContents = new[]
            {
                ("minhanh", "Món này làm theo hướng dẫn rất dễ, cả nhà mình ăn hết sạch trong một bữa!"),
                ("hoangnam", "Mình mới thử nấu cuối tuần vừa rồi, hương vị rất vừa miệng và thơm."),
                ("thutrang", "Công thức chi tiết, bước nào cũng rõ ràng. Cảm ơn tác giả đã chia sẻ!"),
                ("quocbao", "Mình giảm bớt một chút đường so với công thức gốc, ăn thanh hơn hẳn."),
                ("lanhuong", "Lần đầu nấu món này mà thành công ngoài mong đợi, chồng mình khen ngon mãi."),
                ("minhanh", "Nguyên liệu dễ tìm ở chợ gần nhà, thời gian chuẩn bị cũng nhanh nữa."),
                ("hoangnam", "Mẹo nhỏ: nên ướp lâu hơn 10 phút cho gia vị thấm đều hơn nhé mọi người."),
                ("thutrang", "Nhìn màu sắc thành phẩm bắt mắt quá, tối nay mình sẽ trổ tài làm thử."),
                ("quocbao", "Rất hợp để đổi vị cho bữa cơm gia đình cuối tuần."),
                ("lanhuong", "Mình làm cho bé nhà mình ăn mà bé thích mê luôn."),
                ("minhanh", "Cảm ơn web đã tổng hợp công thức hay, mình lưu lại để nấu dần."),
                ("hoangnam", "Nước sốt pha theo tỷ lệ này chuẩn vị nhà hàng luôn đó ạ."),
                ("thutrang", "Mình thêm chút rau thơm nữa ăn kèm thấy dậy mùi hơn rất nhiều."),
                ("quocbao", "Hướng dẫn từng bước dễ hiểu, người mới tập nấu như mình cũng làm được."),
                ("lanhuong", "Món này ăn nóng với cơm trắng là hết sảy!"),
                ("minhanh", "Đã nấu thử 2 lần rồi và lần nào cũng ngon, rất đáng thử nhé mọi người."),
                ("hoangnam", "Thời gian nấu vừa chuẩn, thịt mềm mà không bị khô."),
                ("thutrang", "Hình ảnh minh họa đẹp, đọc công thức thôi đã thấy đói bụng rồi."),
                ("quocbao", "Mình dùng nồi chiên không dầu ở bước cuối cũng ra thành phẩm rất ổn."),
                ("lanhuong", "Tuyệt vời! Sẽ giới thiệu công thức này cho hội bạn thân cùng làm.")
            };

            var targetDate = new DateTime(2026, 11, 21, 11, 0, 0);
            for (int i = 0; i < sampleContents.Length; i++)
            {
                var (username, content) = sampleContents[i];
                var maCongThuc = recipeIds[i % recipeIds.Count];
                db.BinhLuans.Add(new BinhLuan
                {
                    MaCongThuc = maCongThuc,
                    TenDangNhap = username,
                    NoiDung = content,
                    NgayBinhLuan = targetDate
                });
            }
            db.SaveChanges();
        }
    }
}
