
using Microsoft.EntityFrameworkCore;
using MonsterBattleGame.Application.Interfaces;
using MonsterBattleGame.Application.Services;
using MonsterBattleGame.Domain.Interfaces;
using MonsterBattleGame.Infrastructure.Data;
using MonsterBattleGame.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

#region Controllers + Swagger

// Add controllers for the API endpoints.
builder.Services.AddControllers();

// Swagger is used to test the API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#endregion

#region DbContext (EF Core)

// The connection string is configured through appsettings.json
// locally and environment variables in Docker Compose.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure();
        }
    )
);

#endregion

#region Dependency Injection - Repositories

// Generic repository.
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Specific repositories.
builder.Services.AddScoped<IMonsterRepository, MonsterRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBattleRepository, BattleRepository>();

#endregion

#region Dependency Injection - Services

// Application services.
builder.Services.AddScoped<IMonsterService, MonsterService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IBattleService, BattleService>();

#endregion

var app = builder.Build();

#region Database Migration

// Apply pending Entity Framework migrations on startup.
// Docker Compose will ensure that SQL Server is healthy first.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    dbContext.Database.Migrate();
}

#endregion

#region Middleware

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// The API communicates over HTTP internally in Docker.
// HTTPS termination is not needed for this internal connection.
app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();
