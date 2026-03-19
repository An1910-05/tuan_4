using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using tuan_3.Models;
using tuan_3.Repositories;
using tuan_3.Utility;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddDefaultTokenProviders()
.AddDefaultUI()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { SD.Role_Admin, SD.Role_Employee, SD.Role_Company, SD.Role_Customer })
    {
        if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
            roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
    }

    if (!context.Categories.Any())
    {
        var categories = new List<Category>
        {
            new Category { Name = "Điện thoại" },
            new Category { Name = "Laptop" },
            new Category { Name = "Máy tính bảng" },
            new Category { Name = "Phụ kiện" }
        };
        context.Categories.AddRange(categories);
        context.SaveChanges();

        var products = new List<Product>
        {
            new Product { Name = "iPhone 15",          Price = 22990000, Description = "Điện thoại Apple iPhone 15 128GB",          CategoryId = categories[0].Id },
            new Product { Name = "Samsung Galaxy S24",  Price = 19990000, Description = "Điện thoại Samsung Galaxy S24 256GB",        CategoryId = categories[0].Id },
            new Product { Name = "MacBook Air M3",      Price = 27990000, Description = "Laptop Apple MacBook Air M3 13 inch",         CategoryId = categories[1].Id },
            new Product { Name = "iPad Pro M4",         Price = 29990000, Description = "Máy tính bảng Apple iPad Pro M4 11 inch",     CategoryId = categories[2].Id },
            new Product { Name = "AirPods Pro 2",       Price = 5990000,  Description = "Tai nghe không dây Apple AirPods Pro 2",      CategoryId = categories[3].Id }
        };
        context.Products.AddRange(products);
        context.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
