using Microsoft.EntityFrameworkCore;
using webapi.Datas;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
