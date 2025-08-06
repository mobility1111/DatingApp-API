using DatingApp.Data;
using DatingApp.Entities;
using DatingApp.Extensions;
using DatingApp.Interfaces;
using DatingApp.Middleware;
using DatingApp.Services;
using DatingApp.SignalR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSignalR();
builder.Services.AddScoped<IPhotoService, PhotoService>();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Dating App API",
        Version = "v1",
    });
    // Security definitions for JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.\r\n\r\n" +
                     "Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\n" +
                     "Example: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    // Security requirement
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<DataContext>();
        await context.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        await SeedRolesAndAdmin(roleManager, userManager);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during migration or seeding");
    }
}

// Configure CORS
app.UseCors(policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .WithOrigins("http://localhost:62231") // Your Angular app URL/port
    .AllowCredentials());

if (app.Environment.IsDevelopment())
{
    app.UseMiddleware<ExceptionMiddleware>();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dating App API v1");
        c.DefaultModelsExpandDepth(-1);
    });
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Map controllers and hubs
app.MapControllers();
app.MapHub<PresenceHub>("hubs/presence");
app.MapHub<MessageHub>("hubs/message"); 

async Task SeedRolesAndAdmin(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
{
    // Define roles
    var roles = new List<string> { "Member", "Admin", "Moderator" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new AppRole { Name = role });
        }
    }

    // Seed admin user
    var adminUser = await userManager.FindByNameAsync("admin");
    if (adminUser == null)
    {
        adminUser = new AppUser { UserName = "admin" };
        await userManager.CreateAsync(adminUser, "Admin123!"); // Your admin password
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}

app.Run();



















//using DatingApp.Data;
//using DatingApp.Entities;
//using DatingApp.Extensions;
//using DatingApp.Interfaces;
//using DatingApp.Middleware;
//using DatingApp.Services;
//using DatingApp.SignalR;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.OpenApi.Models;

//var builder = WebApplication.CreateBuilder(args);

//// Add services
//builder.Services.AddControllers();
//builder.Services.AddApplicationServices(builder.Configuration);
//builder.Services.AddIdentityServices(builder.Configuration);
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddScoped<IPhotoService, PhotoService>();


//builder.Services.AddSwaggerGen(options =>
//{
//    options.SwaggerDoc("v1", new OpenApiInfo
//    {
//        Title = "Dating App API",
//        Version = "v1",
//    });

//    //Security Definition for JWT
//    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Description = "JWT Authorization header using the Bearer scheme.\r\n\r\n" +
//                     "Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\n" +
//                     "Example: 'Bearer 12345abcdef'",
//        Name = "Authorization",
//        In = ParameterLocation.Header,
//        Type = SecuritySchemeType.ApiKey,
//        Scheme = "Bearer"
//    });

//    //Security Requirement for JWT
//    options.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            new string[] { }
//        }
//    });
//});

//var app = builder.Build();

////Seed the database
//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;
//    try
//    {
//        var context = services.GetRequiredService<DataContext>();
//        await context.Database.MigrateAsync();

//        var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
//        var userManager = services.GetRequiredService<UserManager<AppUser>>();

//        //Seed roles and admin user
//        await SeedRolesAndAdmin(roleManager, userManager);
//    }
//    catch (Exception ex)
//    {
//        var logger = services.GetRequiredService<ILogger<Program>>();
//        logger.LogError(ex, "An error occurred during migration or seeding");
//    }
//}


//app.UseCors(policy => policy.AllowAnyHeader().AllowCredentials().AllowAnyMethod());

//if (app.Environment.IsDevelopment())
//{
//    app.UseMiddleware<ExceptionMiddleware>();
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dating App API v1");
//        c.DefaultModelsExpandDepth(-1); // Hide schemas section by default
//    });
//}

//app.UseHttpsRedirection();
//app.UseAuthentication();
//app.UseAuthorization();
//app.MapControllers();
//app.MapHub<PresenceHub>("hubs/presence");
//app.Run();

//// Method to seed roles and an admin user
//async Task SeedRolesAndAdmin(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
//{
//    // List of roles to be created
//    var roles = new List<string> { "Member", "Admin", "Moderator" };

//    foreach (var role in roles)
//    {
//        if (!await roleManager.RoleExistsAsync(role))
//        {
//            await roleManager.CreateAsync(new AppRole { Name = role });
//        }
//    }

//    // Create an admin user if it doesn't exist
//    var adminUser = await userManager.FindByNameAsync("admin");
//    if (adminUser == null)
//    {
//        adminUser = new AppUser { UserName = "admin" };
//        await userManager.CreateAsync(adminUser, "Admin123!"); // Change the password
//        await userManager.AddToRoleAsync(adminUser, "Admin");
//    }
//}










