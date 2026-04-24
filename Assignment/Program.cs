using Assignment.BackgroundServices;
using Assignment.Repositories;
using Assignment.Services;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<IGeoLocationService, IpApiGeoLocationService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
    client.DefaultRequestHeaders.Add("User-Agent", "IpGuard/1.0");
});

builder.Services.AddSingleton<ICountryRepository, InMemoryCountryRepository>();
builder.Services.AddSingleton<ILogRepository, InMemoryLogRepository>();

builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<IIpService, IpService>();

builder.Services.AddHostedService<TemporalBlockCleanupService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "IpGuard API",
        Version = "v1",
        Description = "Manage blocked countries and validate IP addresses with geolocation.",
        Contact = new OpenApiContact { Name = "IpGuard" }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));


var app = builder.Build();


app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
