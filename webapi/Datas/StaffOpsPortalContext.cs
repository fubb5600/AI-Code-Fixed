using Microsoft.EntityFrameworkCore;
using webapi.Enums;
using webapi.Models;
using webapi.Utilities;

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
    public virtual DbSet<TakeLeaveSetting> TakeLeaveSetting { get; set; } = null!;
    public virtual DbSet<AnnualLeaveRule> AnnualLeaveRule { get; set; } = null!;
    public virtual DbSet<TakeLeaveDaysRule> TakeLeaveDaysRule { get; set; } = null!;
    public virtual DbSet<AnnouncePublish> AnnouncePublish { get; set; } = null!;
    public virtual DbSet<AnnouncePublishFile> AnnouncePublishFile { get; set; } = null!;
    public virtual DbSet<EventCalendar> EventCalendar { get; set; } = null!;
    public virtual DbSet<EventCalendarWithPeople> EventCalendarWithPeople { get; set; } = null!;
    public virtual DbSet<StampApply> StampApply { get; set; } = null!;
    public virtual DbSet<StampType> StampType { get; set; } = null!;
    public virtual DbSet<Invoice> Invoice { get; set; } = null!;
    public virtual DbSet<RequestType> RequestType { get; set; } = null!;
    public virtual DbSet<TravelExpense> TravelExpense { get; set; } = null!;
    public virtual DbSet<RequestApproval> RequestApproval { get; set; } = null!;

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
        modelBuilder
           .Entity<AnnualLeaveRule>().HasData(
               System.Enum.GetValues(typeof(AnnualLeaveRuleEnum))
                  .Cast<AnnualLeaveRuleEnum>()
                  .Select(e => new AnnualLeaveRule()
                  {
                      Id = e,
                      Name = e.ToString(),
                      Description = e.GetEnumDescription(),
                      AnnualLeaveDays = e.GetAnnualLeaveDays(),
                      AnnualLeaveHours = e.GetAnnualLeaveHours(),
                      AnnualLeaveYears = e.GetAnnualLeaveYears()
                  })
           );
        modelBuilder
          .Entity<StampType>().HasData(
              System.Enum.GetValues(typeof(StampEnum))
                  .Cast<StampEnum>()
                  .Select(e => new StampType()
                  {
                      Id = e,
                      TypeName = e.ToString(),
                  })
          );
        modelBuilder
          .Entity<RequestType>().HasData(
              System.Enum.GetValues(typeof(RequestTypeEnum))
                  .Cast<RequestTypeEnum>()
                  .Select(e => new RequestType()
                  {
                      Id = e,
                      TypeName = e.ToString(),
                  })
          );
    }
}
