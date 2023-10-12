using Microsoft.EntityFrameworkCore;
using webapi.Enums;
using webapi.Models;

namespace webapi.Datas;

public class StaffOpsPortalContext : DbContext
{
    public StaffOpsPortalContext(DbContextOptions<StaffOpsPortalContext> options) : base(options) { }
    public virtual DbSet<UserInfo> UserInfo { get; set; } = null!;
    public virtual DbSet<SignIn> SignIn { get; set; } = null!;
    public virtual DbSet<SignInStatusType> SignInStatusType { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<SignInStatusType>().HasData(
                System.Enum.GetValues(typeof(SignInStatusTypeEnum))
                    .Cast<SignInStatusTypeEnum>()
                    .Select(e => new SignInStatusType()
                    {
                        Id = e,
                        TypeName = e.ToString(),
                    })
            );
    }
}
