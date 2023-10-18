using Microsoft.EntityFrameworkCore;
using webapi.Datas;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Repository;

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

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//StaffOpsPortal
builder.Services.AddTransient<IUserInfoRepository, UserInfoRepository>();
builder.Services.AddTransient<ISignInRepository, SignInRepository>();
builder.Services.AddTransient<ITakeLeaveTypeRepository, TakeLeaveTypeRepository>();
builder.Services.AddTransient<ITakeLeaveRepository, TakeLeaveRepository>();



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
