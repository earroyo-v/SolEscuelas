using Elek.Application.Repositories;
using Elek.Application.Services.Profesores;
using Elek.Application.Services.Escuelas;
using Elek.Infrastructure.Implementation;
using Elek.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Elek.Application.Services.Alumnos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IEscuelaService, EscuelaService>();
builder.Services.AddScoped<IEscuelaRepository, EscuelaImp>();
builder.Services.AddScoped<IProfesorService, ProfesorService>();
builder.Services.AddScoped<IProfesorRepository, ProfesorImp>();
builder.Services.AddScoped<IAlumnoService, AlumnoService>();
builder.Services.AddScoped<IAlumnoRepository, AlumnoImp>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
