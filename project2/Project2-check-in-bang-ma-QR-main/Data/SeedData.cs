using EventHub.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Data
{
    public class SeedData
    {
        public static readonly string[] Roles = { "QuanTriVien", "BanToChuc" ,"NhanVienCheckIn","NguoiThamDu"};
        public static async Task Initialize(IServiceProvider sp)
        {
            var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = sp.GetRequiredService<UserManager<IdentityUser>>();
            var dbContext = sp.GetRequiredService<EventHubContext>();
            // tao roles trong Identity va bang VaiTro
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
                if (!await dbContext.VaiTros.AnyAsync(v => v.TenVaiTro == role))
                {
                    dbContext.VaiTros.Add(new VaiTro { TenVaiTro = role });
                }
            }
            await dbContext.SaveChangesAsync();

            // tao tai khoan admin neu chua co
            const string adminEmail = "lhhoang@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "QuanTriVien");
                }
            }
            else if (!await userManager.IsInRoleAsync(adminUser, "QuanTriVien"))
            {
                await userManager.AddToRoleAsync(adminUser, "QuanTriVien");
            }

            // dong bo voi bang nguoi dung trong csdl (dung chung Id voi Identity)
            var adminRole = await dbContext.VaiTros.FirstOrDefaultAsync(v => v.TenVaiTro == "QuanTriVien");
            if (adminUser != null && adminRole != null)
            {
                var existingById = await dbContext.NguoiDungs
                    .AnyAsync(n => n.MaNguoiDung == adminUser.Id);
                if (!existingById)
                {
                    var existingByEmail = await dbContext.NguoiDungs
                        .Include(n => n.SuKiens)
                        .Include(n => n.DangKies)
                        .Include(n => n.PhanCongCheckIns)
                        .FirstOrDefaultAsync(n => n.Email == adminEmail);

                    if (existingByEmail != null
                        && !existingByEmail.SuKiens.Any()
                        && !existingByEmail.DangKies.Any()
                        && !existingByEmail.PhanCongCheckIns.Any())
                    {
                        dbContext.NguoiDungs.Remove(existingByEmail);
                        await dbContext.SaveChangesAsync();
                        existingByEmail = null;
                    }

                    if (existingByEmail == null)
                    {
                        dbContext.NguoiDungs.Add(new NguoiDung
                        {
                            MaNguoiDung = adminUser.Id,
                            MaVaiTro = adminRole.MaVaiTro,
                            HoTen = "Admin",
                            Email = adminEmail,
                            BiKhoa = false,
                            NgayTao = DateTime.UtcNow
                        });
                        await dbContext.SaveChangesAsync();
                    }
                }
            }

            // tao chu de mau neu chua co
            if (!await dbContext.ChuDes.AnyAsync())
            {
                dbContext.ChuDes.AddRange(
                    new ChuDe { TenChuDe = "Công nghệ & AI", MoTa = "Hội thảo công nghệ, trí tuệ nhân tạo, lập trình và chuyển đổi số." },
                    new ChuDe { TenChuDe = "Khởi nghiệp & Kinh doanh", MoTa = "Chia sẻ kinh nghiệm khởi nghiệp, quản trị doanh nghiệp và đầu tư." },
                    new ChuDe { TenChuDe = "Thiết kế & Sáng tạo", MoTa = "UI/UX, đồ họa, sản phẩm số và tư duy thiết kế." },
                    new ChuDe { TenChuDe = "Marketing & Truyền thông", MoTa = "Chiến lược thương hiệu, truyền thông số và tăng trưởng." },
                    new ChuDe { TenChuDe = "Kỹ năng & Phát triển bản thân", MoTa = "Định hướng nghề nghiệp, kỹ năng mềm và lãnh đạo." },
                    new ChuDe { TenChuDe = "Cộng đồng & Workshop", MoTa = "Hoạt động giao lưu cộng đồng và thực hành chuyên sâu." }
                );
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
