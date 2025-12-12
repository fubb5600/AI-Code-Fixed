using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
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

var builder = WebApplication.CreateBuilder(args);

// -------------------- MVC + Filters + JSON --------------------
builder.Services
    .AddControllers(options =>
    {
        options.Filters.Add(new CustomExceptionFilterAttribute());
        options.Filters.Add(new CustomResultFilterAttribute());
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// -------------------- AutoMapper --------------------
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// -------------------- Authentication (JWT) --------------------
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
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

builder.Services.AddAuthorization();

// -------------------- Helpers (HttpContext / UrlHelper) --------------------
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
builder.Services.AddScoped<IUrlHelper>(sp =>
{
    var actionContext = sp.GetRequiredService<IActionContextAccessor>().ActionContext;
    var factory = sp.GetRequiredService<IUrlHelperFactory>();
    return factory.GetUrlHelper(actionContext);
});

// -------------------- Swagger (with JWT) --------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "在此輸入 JWT：Bearer {token}",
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

// -------------------- App Services --------------------
builder.Services.AddScoped<TokenService>();
builder.Services.AddTransient<FileManagementService>();
builder.Services.AddScoped<CaculateUtility>();
builder.Services.AddScoped<EMailUtility>();
builder.Services.AddScoped<DownloadManagementService>();

// Repositories (StaffOpsPortal)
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
builder.Services.AddTransient<ICompanyRepository, CompanyRepository>();

// AddTime
builder.Services.AddTransient<IAddTimeRepository, AddTimeRepository>();

// -------------------- EF Core --------------------
builder.Services.AddDbContext<StaffOpsPortalContext>(x =>
    x.UseSqlServer(builder.Configuration.GetConnectionString("StaffOpsPortal")));

// -------------------- Upload size (Excel import needs this) --------------------
builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50MB
});

// -------------------- CORS --------------------
// Vite 預設是 http://localhost:5173（非 https）；兩個都放行最保險
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", p =>
        p.WithOrigins("http://localhost:5173", "https://localhost:5173")
         .AllowAnyHeader()
         .AllowAnyMethod());
    // 若需要攜帶 Cookie 或授權憑證，額外加上 .AllowCredentials()
});

var app = builder.Build();

// -------------------- Pipeline --------------------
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

app.UseHttpsRedirection();        // 若本機憑證有問題，可暫時註解
app.UseRouting();

app.UseCors("AllowSpecificOrigin");

app.UseAuthentication();          // ✅ 一定要在 Authorization 之前
app.UseAuthorization();

app.MapControllers();

app.Run();
