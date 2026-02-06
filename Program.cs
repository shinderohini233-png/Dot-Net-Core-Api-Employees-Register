using EmployeesApi.Middlewares;
using EmployeesApi.Repository.Interface;
using EmployeesApi.Repository.Service;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(opt =>
{

    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "Employees API", Version = "v1" });
    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Access Token Authorization header using the Bearer scheme."
    });

    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
     });
});
//here register automapper 
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddSingleton<ILogger, LoggerService>();
builder.Services.AddScoped<MasterInterface, MasterService>();
builder.Services.AddScoped<EmployeeInterface, EmployeeService>();


builder.Services.AddLogging(logging =>
{
 logging.ClearProviders(); // optional (clear providers already added)
    logging.AddFile(builder.Configuration["Logging:LogFilePath"].ToString());
});


var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseWhen(context =>
!context.Request.Path.StartsWithSegments("/api/Login") &&
!context.Request.Path.StartsWithSegments("/api/Register"),
appBuilder =>
{
    appBuilder.UseMiddleware<JWTTokenReqMiddleware>();
});
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
