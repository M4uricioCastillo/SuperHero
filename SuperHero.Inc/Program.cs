using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// 1. Configurar Controladores y Rutas en Kebab-Case
builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new SuperHero.Inc.Shared.Infrastructure.Interfaces.ASP.Configuration.KebabCaseRouteNamingConvention());
});

// 2. Configurar la Base de Datos MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<SuperHero.Inc.Shared.Infrastructure.Persistence.EFC.Configuration.AppDbContext>(options =>
{
    if (connectionString != null)
    {
        options.UseMySQL(connectionString); 
    }
});

// 3. INYECCIÓN DE DEPENDENCIAS

// -> Shared Bounded Context (El genérico)
builder.Services.AddScoped<SuperHero.Inc.Shared.Domain.Repositories.IUnitOfWork, SuperHero.Inc.Shared.Infrastructure.Persistence.EFC.Repositories.UnitOfWork>();

// -> Hero Bounded Context (El negocio)
builder.Services.AddScoped<SuperHero.Inc.Hero.Domain.Repositories.IHeroRepository, SuperHero.Inc.Hero.Infrastructure.Persistence.EFC.Repositories.HeroRepository>();
builder.Services.AddScoped<SuperHero.Inc.Hero.Application.Services.IHeroCommandService, SuperHero.Inc.Hero.Application.Internal.CommandServices.HeroCommandService>();

// 4. Configurar Swagger (OpenAPI)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations(); // Permite usar tags XML
});

var app = builder.Build();

// 5. Autogenerar la base de datos al arrancar
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<SuperHero.Inc.Shared.Infrastructure.Persistence.EFC.Configuration.AppDbContext>();
    context.Database.EnsureCreated(); 
}

// 6. Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

