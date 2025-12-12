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
    public virtual DbSet<FieldWork> FieldWork { get; set; } = null!;
    public virtual DbSet<FieldLocation> FieldLocation { get; set; } = null!;
    public virtual DbSet<AnnualLeave> AnnualLeave { get; set; } = null!;
    public virtual DbSet<AnnualLeaveRule> AnnualLeaveRule { get; set; } = null!;
    public virtual DbSet<Settlement> Settlement { get; set; } = null!;
    public virtual DbSet<AnnouncePublish> AnnouncePublish { get; set; } = null!;
    public virtual DbSet<AnnouncePublishFile> AnnouncePublishFile { get; set; } = null!;
    public virtual DbSet<EventCalendar> EventCalendar { get; set; } = null!;
    public virtual DbSet<EventCalendarWithPeople> EventCalendarWithPeople { get; set; } = null!;
    public virtual DbSet<StampApply> StampApply { get; set; } = null!;
    public virtual DbSet<StampApplyFile> StampApplyFile { get; set; } = null!;
    public virtual DbSet<StampType> StampType { get; set; } = null!;
    public virtual DbSet<StampTypeFile> StampTypeFile { get; set; } = null!;
    public virtual DbSet<FeeApply> FeeApply { get; set; } = null!;
    public virtual DbSet<PaymentType> PaymentType { get; set; } = null!;
    public virtual DbSet<FeeApplyApproval> FeeApplyApproval { get; set; } = null!;
    public virtual DbSet<ProjectManagement> ProjectManagement { get; set; } = null!;
    public virtual DbSet<DocumentType> DocumentType { get; set; } = null!;
    public virtual DbSet<CompanyBenefits> CompanyBenefits { get; set; } = null!;
    public virtual DbSet<Authority> Authority { get; set; } = null!;
    public virtual DbSet<Group> Group { get; set; } = null!;
    public virtual DbSet<Page> Page { get; set; } = null!;
    public virtual DbSet<PageSub> PageSub { get; set; } = null!;
    public virtual DbSet<PageFunction> PageFunction { get; set; } = null!;
    public virtual DbSet<PersonalInfo> PersonalInfo { get; set; } = null!;
    public virtual DbSet<WorkExperience> WorkExperience { get; set; } = null!;
    public virtual DbSet<FamilyBackground> FamilyBackground { get; set; } = null!;
    public virtual DbSet<AchievementExperience> AchievementExperience { get; set; } = null!;
    public virtual DbSet<SkillRecord> SkillRecord { get; set; } = null!;
    public virtual DbSet<Certificate> Certificate { get; set; } = null!;
    public virtual DbSet<Company> Company { get; set; } = null!;
    public virtual DbSet<AddTime> AddTime { get; set; } = null!;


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
          .Entity<PaymentType>().HasData(
              System.Enum.GetValues(typeof(PaymentTypeEnum))
                  .Cast<PaymentTypeEnum>()
                  .Select(e => new PaymentType()
                  {
                      Id = e,
                      TypeName = e.ToString(),
                  })
          );
    }
}
