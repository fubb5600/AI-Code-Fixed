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
    public virtual DbSet<TakeLeave> TakeLeave { get; set; } = null!;
    public virtual DbSet<TakeLeaveType> TakeLeaveType { get; set; } = null!;
    public virtual DbSet<SickLeaveFile> SickLeaveFile { get; set; } = null!;
    public virtual DbSet<FieldWork> FieldWork { get; set; } = null!;
    public virtual DbSet<CooperationUnit> CooperationUnit { get; set; } = null!;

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
        modelBuilder
           .Entity<TakeLeaveType>().HasData(
               System.Enum.GetValues(typeof(TakeLeaveTypeEnum))
                   .Cast<TakeLeaveTypeEnum>()
                   .Select(e => new TakeLeaveType()
                   {
                       Id = e,
                       TypeName = e.ToString(),
                   })
           );
    }
}
