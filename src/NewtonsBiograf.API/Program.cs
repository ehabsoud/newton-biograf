using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NewtonsBiograf.API.Data;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.Models;
using NewtonsBiograf.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register DbContext for SQLite
builder.Services.AddDbContext<CinemaDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Identity for users and roles
builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<CinemaDbContext>()
    .AddDefaultTokenProviders();

//Register Repository 
builder.Services.AddScoped(typeof(ICinemaRepository<>), typeof(CinemaRepository<>));

// Register AuthService
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IMovieService, MovieService>();


// Register controllers
builder.Services.AddControllers();
// ---- CORS ----
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ---- NYTT: Aktivera CORS (måste ligga innan MapControllers) --//

app.UseCors("AllowFrontend");



// Runs Seeded roles automatically on start 
if (!EF.IsDesignTime)
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        await DbInitializer.SeedRolesAsync(roleManager);
    }
}

app.MapControllers();

app.Run();
