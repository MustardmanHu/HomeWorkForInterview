using HomeworkForInterview.Repository.Models;
using HomeworkForInterview.Repository.Repository;
using HomeworkForInterview.Web.Service.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

#region Dependency Injection
//DI注入
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
#endregion

#region 使用Configuration取得appsettings內的連接字串
//取得appsettings內的連接字串
builder.Services.Configure<DBList>(builder.Configuration.GetSection("ConnectionStrings"));
#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=SearchList}");

app.Run();
