var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// 1. 加入分散式記憶體快取（必須）
builder.Services.AddDistributedMemoryCache();
builder.Services.AddHttpContextAccessor();//需要用到 HttpContext
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "UserSession"; // 自訂 Cookie 名稱
    options.IdleTimeout = TimeSpan.FromDays(1); // 設定 Session 的閒置逾時時間

    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.Use(async (context, next) =>
{
    context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    context.Response.Headers["Pragma"] = "no-cache";
    context.Response.Headers["Expires"] = "0";
    await next();
});

app.UseHttpsRedirection();// 強制 HTTPS
app.UseStaticFiles();// 啟用靜態文件

app.UseRouting();// 啟用路由中介軟體

app.UseAuthorization();// 啟用授權中介軟體


app.UseSession();// 啟用 Session 中介軟體



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Start}/{id?}");

app.Run();
