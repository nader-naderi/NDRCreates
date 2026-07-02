using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NDRCreates.Data;
using NDRCreates.Models.Entities;
using NDRCreates.Repositories;
using NDRCreates.Services;
using NDRCreates.Services.FileUploadService;

var builder = WebApplication.CreateBuilder(args);

// ===== 1️⃣ Connection String & DbContext with Retry =====
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                       ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
        sqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null)
    )
);

// ===== 2️⃣ Identity Setup =====
builder.Services.AddIdentity<BasicUser, BasicRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();

// ===== 3️ Developer Exception Page =====
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();


// ===== 4️ Register Repositories =====
builder.Services.AddScoped<IBlogPostRepository, BlogPostRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IUnityPackageRepository, UnityPackageRepository>();

// ===== 4️ Register Services =====
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IUnityPackageService, UnityPackageService>();
builder.Services.AddScoped<IBlogPostService, BlogPostService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

var app = builder.Build();

// ===== 5️⃣ HTTP Pipeline =====
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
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
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<BasicRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<BasicUser>>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    try
    {
        // 1. Ensure Roles exist
        var roles = new[] { "Admin", "Manager", "Subscriber" };
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new BasicRole(roleName));
                if (!roleResult.Succeeded)
                {
                    logger.LogError("❌ Failed to create role '{Role}': {Errors}",
                        roleName, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                }
                else
                {
                    logger.LogInformation("✅ Role '{Role}' created successfully.", roleName);
                }
            }
        }

        // 2. Get Admin account details from config
        string adminEmail = config["AdminUser:Email"] ?? "2200Stellaris@Gamail.com";
        string adminUserName = config["AdminUser:UserName"] ?? "naderNaderi";
        string adminPassword = config["AdminUser:Password"] ?? "123N@va123!";

        // 3. Check if the user exists
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            // 3a. Create the admin account
            adminUser = new BasicUser
            {
                UserName = adminUserName,
                Email = adminEmail,
                EmailConfirmed = true
            };

            await userManager.ConfirmEmailAsync(adminUser, "2200stellaris@gmail.com");

            var createResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (!createResult.Succeeded)
            {
                logger.LogError("❌ Failed to create admin user '{Email}': {Errors}",
                    adminEmail, string.Join(", ", createResult.Errors.Select(e => e.Description)));
                return;
            }

            logger.LogInformation("✅ Admin user '{Email}' created successfully.", adminEmail);
        }
        else
        {
            logger.LogInformation("ℹ️ Admin user '{Email}' already exists.", adminEmail);
        }

        // 4. Ensure Admin role assignment
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            var roleAssignResult = await userManager.AddToRoleAsync(adminUser, "Admin");
            if (!roleAssignResult.Succeeded)
            {
                logger.LogError("❌ Failed to assign 'Admin' role to '{Email}': {Errors}",
                    adminEmail, string.Join(", ", roleAssignResult.Errors.Select(e => e.Description)));
            }
            else
            {
                logger.LogInformation("✅ Admin role assigned to '{Email}' successfully.", adminEmail);
            }
        }
        else
        {
            logger.LogInformation("ℹ️ User '{Email}' is already an Admin.", adminEmail);
        }
    }
    catch (Exception ex)
    {
        logger.LogCritical(ex, "🚨 Critical error during roles and admin initialization.");
        throw;
    }
}

app.Run();
