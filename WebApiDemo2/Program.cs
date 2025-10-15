using Business.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DataAccess.Abstract;
using WebApiDemo2.Mapping;
using DataAccess.Concrete.EntityFramework;
using Business.Concrete;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<FilmContext>(options =>
    options.UseSqlServer(
        "Server=.;Database=FilmDb;Integrated Security=SSPI;TrustServerCertificate=True;Trusted_Connection=True;"
        //,b => b.MigrationsAssembly("DataAccess")
    )
);
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddScoped<IFilmService, FilmManager>();
builder.Services.AddScoped<IFilmListingsDal, FilmListingsDal>();
builder.Services.AddScoped<IDirectorService, DirectorManager>();
builder.Services.AddScoped<IFilmDirectorsDal, FilmDirectorsDal>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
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

app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
