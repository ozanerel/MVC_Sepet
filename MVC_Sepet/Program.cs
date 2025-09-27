using Microsoft.EntityFrameworkCore;
using MVC_Sepet.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Services
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<NorthwndContext>(options=>options.UseSqlServer(connectionString));

//Session : Server tarafýnda oturum olarak tutulan bilgilerin ait olduðu alanlardýr. Bu alan server'ýn RAM içerisinde tutulur.
builder.Services.AddSession(session =>
{
    session.Cookie.Name = "product_cart"; //Çerez ismi
    session.IdleTimeout = TimeSpan.FromMinutes(5); //Sessiondaki datalar bu süre boyunca tutulur.
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession(); //Session'ý kullanabilmek için bu middleware'i eklememiz gerekiyor.

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
