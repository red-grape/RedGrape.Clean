using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RedGrape.DB.ProjectName;
using RedGrape.Rest.Configuration;
using System.Text;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
var swaggerProjectName = builder.Environment.ApplicationName.Replace(".Rest", string.Empty);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<ProjectNameDbContext>(dbContectOptionBuilder =>
{
    var conncetionString = builder.Configuration.GetConnectionString("ProjectNameDbContext");
    dbContectOptionBuilder.UseSqlServer(conncetionString);
});
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));
builder.Services.AddApplicationsServices();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = $"{swaggerProjectName} API", Version = "v1" });
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

var app = builder.Build();

app.UseSerilogRequestLogging();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", $"{swaggerProjectName} API-V1");
    });
}

app.UseAuthorization();
//app.UseAuthentication();
app.MapControllers();
app.UseMiddleware<GlobalExeptionHandlingMiddleware>();

app.Run();
