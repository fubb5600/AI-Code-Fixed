using Microsoft.EntityFrameworkCore;
using webapi.Models;

namespace webapi.Datas
{
    public class StaffOpsPortalContext : DbContext
    {
        public StaffOpsPortalContext(DbContextOptions<StaffOpsPortalContext> options) : base(options) { }
        public virtual DbSet<UserInfo> UserInfo { get; set; } = null!;
        public virtual DbSet<SignIn> SignIn { get; set; } = null!;
    }
}
