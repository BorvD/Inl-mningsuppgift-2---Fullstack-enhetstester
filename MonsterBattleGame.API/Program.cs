using Microsoft.EntityFrameworkCore;
using MonsterBattleGame.Application.Interfaces;
using MonsterBattleGame.Application.Services;
using MonsterBattleGame.Domain.Interfaces;
using MonsterBattleGame.Infrastructure.Data;
using MonsterBattleGame.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

#region Controllers + Swagger

// Lägger till controllers (API endpoints)
builder.Services.AddControllers();

// Swagger används för att testa API:t i webbläsaren
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#endregion

#region DbContext (EF Core)

// Kopplar databasen via connection string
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

// Generic Repository (kan användas av alla entities)
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Specifika repositories
builder.Services.AddScoped<IMonsterRepository, MonsterRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBattleRepository, BattleRepository>();

#endregion

#region Dependency Injection - Services

// Services (Application layer)
builder.Services.AddScoped<IMonsterService, MonsterService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IBattleService, BattleService>();

#endregion

var app = builder.Build();

#region Middleware

// Swagger endast i utvecklingsläge
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Kopplar in authorization pipeline (för framtida JWT)
app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();