using Dapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using MISA.Core.Interfaces.DBContext;
using MISA.Core.Interfaces.Repositories;
using MISA.Core.Interfaces.Services;
using MISA.Core.Mappers;
using MISA.Core.Middlewares;
using MISA.Core.Services;
using MISA.Core.Utils;
using MISA.EmployeeManagementSystem.Api.Validators.EmployeeValidators;
using MISA.Infrastructure.DBContext;
using MISA.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("allowVue", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();

    });
});

builder.Services.AddAutoMapper(
    typeof(EmployeeProfile).Assembly,
    typeof(GenderProfile).Assembly,
    typeof(DepartmentProfile).Assembly
);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
                    {options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;}
                    );

builder.Services.AddValidatorsFromAssemblyContaining<EmployeeAddValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<EmployeeUpdateValidator>();

builder.Services.AddFluentValidationAutoValidation(config =>
{
    config.DisableDataAnnotationsValidation = true;
});

//sửa format dateOnly, tránh bị format từ Date trong sql sang DateTime làm sai cast DateOnly 
SqlMapper.AddTypeHandler(new DateOnlyHandler());

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;


builder.Services.AddSingleton<IDBContext, DBContext>();

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IGenderRepository, GenderRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IGenderService, GenderService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("allowVue");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();


app.MapControllers();

app.Run();
