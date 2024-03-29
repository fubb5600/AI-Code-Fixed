using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using webapi.Datas;
using webapi.DTOs;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Repository;
using webapi.Services;
using webapi.Utilities;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
{
    // 設置全域範圍的過濾器
    options.Filters.Add(new CustomExceptionFilterAttribute());
    options.Filters.Add(new CustomResultFilterAttribute());
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

// Configure AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// 添加身份驗證
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettingsDTO>();

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings!.Issuer,
        ValidAudience = jwtSettings!.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings!.SecretKey))
    };
});
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
builder.Services.AddScoped<IUrlHelper>(x =>
{
    var actionContext = x.GetRequiredService<IActionContextAccessor>().ActionContext;
    var factory = x.GetRequiredService<IUrlHelperFactory>();
    return factory.GetUrlHelper(actionContext);
});

// 授權服務
builder.Services.AddAuthorization();

// 添加 Swagger 相關配置
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "使用 Bearer 方案的 JWT 授權標頭。在下方的文字輸入框中輸入 Token。",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// JWT驗證服務
builder.Services.AddScoped<TokenService>();

// 文件上傳服務
builder.Services.AddTransient<FileManagementService>();

// 工具
builder.Services.AddScoped<CaculateUtility>();

//文件下載服務
builder.Services.AddScoped<DownloadManagementService>();


//StaffOpsPortal
builder.Services.AddTransient<IUserInfoRepository, UserInfoRepository>();
builder.Services.AddTransient<ISignInRepository, SignInRepository>();
builder.Services.AddTransient<ITakeLeaveTypeRepository, TakeLeaveTypeRepository>();
builder.Services.AddTransient<ITakeLeaveRepository, TakeLeaveRepository>();
builder.Services.AddTransient<IFieldWorkRepository, FieldWorkRepository>();
builder.Services.AddTransient<IFieldLocationRepository, FieldLocationRepository>();
builder.Services.AddTransient<IAnnualLeaveRuleRepository, AnnualLeaveRuleRepository>();
builder.Services.AddTransient<IAnnouncePublishRepository, AnnouncePublishRepository>();
builder.Services.AddTransient<IAnnouncePublishFileRepository, AnnouncePublishFileRepository>();
builder.Services.AddTransient<IEventCalendarRepository, EventCalendarRepository>();
builder.Services.AddTransient<IEventCalendarWithPeopleRepository, EventCalendarWithPeopleRepository>();
builder.Services.AddTransient<IStampApplyRepository, StampApplyRepository>();
builder.Services.AddTransient<IStampTypeRepository, StampTypeRepository>();
builder.Services.AddTransient<IFeeApplyRepository, FeeApplyRepository>();
builder.Services.AddTransient<IFeeApplyApprovalRepository, FeeApplyApprovalRepository>();
builder.Services.AddTransient<IPaymentTypeRepository, PaymentTypeRepository>();
builder.Services.AddTransient<IDocumentTypeRepository, DocumentTypeRepository>();
builder.Services.AddTransient<IStampApplyFileRepository, StampApplyFileRepository>();
builder.Services.AddTransient<IProjectManagementRepository, ProjectManagementRepository>();
builder.Services.AddTransient<IStampTypeFileRepository, StampTypeFileRepository>();
builder.Services.AddTransient<ICompanyBenefitsRepository, CompanyBenefitsRepository>();
builder.Services.AddTransient<IAuthorityRepository, AuthorityRepository>();
builder.Services.AddTransient<IGroupRepository, GroupRepository>();
builder.Services.AddTransient<IPersonalInfoRepository, PersonalInfoRepository>();
builder.Services.AddTransient<IAchievementExperienceRepository, AchievementExperienceRepository>();
builder.Services.AddTransient<IFamilyBackgroundRepository, FamilyBackgroundRepository>();
builder.Services.AddTransient<ICertificateRepository, CertificateRepository>();
builder.Services.AddTransient<ISkillRecordRepository, SkillRecordRepository>();
builder.Services.AddTransient<IWorkExperienceRepository, WorkExperienceRepository>();
builder.Services.AddTransient<IAnnualLeaveRepository, AnnualLeaveRepository>();
builder.Services.AddTransient<ISettlementRepository, SettlementRepository>();

//資料庫連線  
//用擴充方法AddDbContext，將服務新增至容器
builder.Services.AddDbContext<StaffOpsPortalContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("StaffOpsPortal")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
