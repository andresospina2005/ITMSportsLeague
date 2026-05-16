using Microsoft.EntityFrameworkCore;

using SportsLeague.DataAccess.Context;

using SportsLeague.DataAccess.Repositories;

using SportsLeague.Domain.Interfaces.Repositories;

using SportsLeague.Domain.Interfaces.Services;

using SportsLeague.Domain.Services;

using SportsLeague.DataAccess.Seeders;  // Agregar este using 

var builder = WebApplication.CreateBuilder(args);


// ── Entity Framework Core ──

builder.Services.AddDbContext<LeagueDbContext>(options =>

options.UseSqlServer(

builder.Configuration.GetConnectionString("DefaultConnection")));


// ── Repositories ──

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<ITeamRepository, TeamRepository>();

builder.Services.AddScoped<IPlayerRepository, PlayerRepository>(); // NUEVO

builder.Services.AddScoped<IRefereeRepository, RefereeRepository>(); // NUEVO

builder.Services.AddScoped<ITournamentRepository, TournamentRepository>(); // NUEVO

builder.Services.AddScoped<ITournamentTeamRepository, TournamentTeamRepository>(); // NUEVO
builder.Services.AddScoped<ISponsorRepository, SponsorRepository>(); // NUEVO
builder.Services.AddScoped<ITournamentSponsorRepository, TournamentSponsorRepository>(); // NUEVO

builder.Services.AddScoped<IMatchRepository, MatchRepository>();
builder.Services.AddScoped<IMatchResultRepository, MatchResultRepository>();
builder.Services.AddScoped<IGoalRepository, GoalRepository>();
builder.Services.AddScoped<ICardRepository, CardRepository>();
builder.Services.AddScoped<IMatchLineupRepository, MatchLineupRepository>();


// ── Services ──

builder.Services.AddScoped<ITeamService, TeamService>();

builder.Services.AddScoped<IPlayerService, PlayerService>(); // NUEVO

builder.Services.AddScoped<IRefereeService, RefereeService>(); // NUEVO

builder.Services.AddScoped<ITournamentService, TournamentService>();
builder.Services.AddScoped<ISponsorService, SponsorService>(); // NUEVO

builder.Services.AddScoped<IMatchService, MatchService>();
builder.Services.AddScoped<IMatchEventService, MatchEventService>();
builder.Services.AddScoped<IMatchLineupService, MatchLineupService>();
builder.Services.AddScoped<SportsLeague.Domain.Helpers.MatchValidationHelper>();


// ── AutoMapper ──

builder.Services.AddAutoMapper(typeof(Program).Assembly);


// ── Controllers ──

builder.Services.AddControllers();


// ── Swagger ──

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();


// ── CORS ──

builder.Services.AddCors(options =>

{

    options.AddPolicy("AllowAll",

    builder => builder.AllowAnyOrigin()

    .AllowAnyMethod()

    .AllowAnyHeader());

});


var app = builder.Build();


// ── Middleware Pipeline ──

app.UseCors("AllowAll");


if (app.Environment.IsDevelopment())

{

    app.UseSwagger();

    app.UseSwaggerUI();

}


app.MapGet("/", () => Results.Redirect("/swagger"));


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();

// ── Repositories (agregar) ── 

builder.Services.AddScoped<IMatchRepository, MatchRepository>();



// ── Services (agregar) ── 

builder.Services.AddScoped<IMatchService, MatchService>();



// ── Repositories (agregar) ── 

builder.Services.AddScoped<IMatchResultRepository, MatchResultRepository>();

builder.Services.AddScoped<IGoalRepository, GoalRepository>();

builder.Services.AddScoped<ICardRepository, CardRepository>();

builder.Services.AddScoped<IMatchLineupRepository, MatchLineupRepository>();



// ── Services (agregar) ── 

builder.Services.AddScoped<IMatchEventService, MatchEventService>();

builder.Services.AddScoped<IMatchLineupService, MatchLineupService>();

builder.Services.AddScoped<SportsLeague.Domain.Helpers.MatchValidationHelper>();



// ── Services (agregar) ── 

builder.Services.AddScoped<IStandingsService, StandingsService>();

builder.Services.AddScoped<IStandingsService, StandingsService>();

// ... después de var app = builder.Build(); 



// ── Data Seeder ── 

using (var scope = app.Services.CreateScope())

{

    var context = scope.ServiceProvider

        .GetRequiredService<LeagueDbContext>();



    await context.Database.MigrateAsync(); // Crea la BD + aplica migraciones 

    await DataSeeder.SeedAsync(context);

}
