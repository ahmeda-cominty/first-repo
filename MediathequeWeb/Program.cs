using Scalar.AspNetCore;

// Builder
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContext<DataContext>();

// Repositories
builder.Services.AddScoped<IAdherentRepository, AdherentRepository>();
builder.Services.AddScoped<IAuteurRepository, AuteurRepository>();
builder.Services.AddScoped<IOeuvreRepository, OeuvreRepository>();
builder.Services.AddScoped<IExemplaireRepository, ExemplaireRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IEmpruntRepository, EmpruntRepository>();

// Services
builder.Services.AddScoped<AdherentService>();
builder.Services.AddScoped<AuteurService>();
builder.Services.AddScoped<OeuvreService>();
builder.Services.AddScoped<ExemplaireService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<EmpruntService>();

// Application
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    SeedData.Initialize();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
