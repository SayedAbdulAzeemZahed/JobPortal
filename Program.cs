using JobPortal.Data;
using JobPortal.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddTransient<IEmailSender , EmailSender>(); // Register EmailSender service

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// Seed the database with roles and admin user
using ( var scope = app.Services.CreateScope() )
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services).Wait();
}

// Configure the HTTP request pipeline.
if ( !app.Environment.IsDevelopment() )
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default" ,
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();


//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddRoles<IdentityRole>()
//    .AddEntityFrameworkStores<ApplicationDbContext>();

//builder.Services.ConfigureApplicationCookie(options =>
//{
//    options.LoginPath = "/Identity/Account/Login";
//    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
//});

//builder.Services.AddTransient<IEmailSender , EmailSender>(); // Register EmailSender service

//builder.Services.AddControllersWithViews();
//builder.Services.AddRazorPages();

//var app = builder.Build();

//// Seed the database with roles and admin user
//using ( var scope = app.Services.CreateScope() )
//{
//    var services = scope.ServiceProvider;
//    try
//    {
//        SeedData.Initialize(services).Wait();
//    }
//    catch ( Exception ex )
//    {
//        // Log any errors that occur during database seeding
//        var logger = services.GetRequiredService<ILogger<Program>>();
//        logger.LogError(ex , "An error occurred seeding the DB.");
//    }
//}

//// Configure the HTTP request pipeline.
//if ( !app.Environment.IsDevelopment() )
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.Use(async (context , next) =>
//{
//    try
//    {
//        await next.Invoke();
//    }
//    catch ( Exception ex )
//    {
//        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
//        logger.LogError(ex , "An unhandled exception occurred during the request pipeline.");
//        throw;
//    }
//});

//app.UseStatusCodePages(async context =>
//{
//    var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
//    var statusCode = context.HttpContext.Response.StatusCode;
//    if ( statusCode == 404 )
//    {
//        logger.LogWarning("Page not found: {RequestPath}" , context.HttpContext.Request.Path);
//    }
//    await context.Next(context.HttpContext);
//});

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default" ,
//    pattern: "{controller=Home}/{action=Index}/{id?}");
//app.MapRazorPages();

//app.Run();
