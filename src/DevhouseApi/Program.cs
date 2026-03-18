using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using DevHouseDomain.Interfaces.InterfaceRepositories;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseInfrastructure.Repositories;
using DevHouseInfrastructure;
using DevHouseApplication.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi;
using System.Reflection;
using System.ComponentModel;
using System.Security.Cryptography.Xml;


var builder = WebApplication.CreateBuilder(args);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        containerBuilder.RegisterType<DeveloperRepository>().As<IDeveloperRepository>();
        containerBuilder.RegisterType<DeveloperService>().As<IDeveloperService>();
        
        containerBuilder.RegisterType<RolesRepository>().As<IRoleRepository>();
        containerBuilder.RegisterType<RolesService>().As<IRoleServices>();
        
        containerBuilder.RegisterType<TeamsRepository>().As<ITeamRepository>();
        containerBuilder.RegisterType<TeamsService>().As<ITeamServices>();

        containerBuilder.RegisterType<ProjectTypesRepository>().As<IProjectTypeRepository>();
        containerBuilder.RegisterType<ProjectTypesService>().As<IProjectTypesServices>();

        containerBuilder.RegisterType<ProjectRepository>().As<IProjectRepository>();
        containerBuilder.RegisterType<ProjectsService>().As<IProjectService>();
    });

builder.Services.AddDbContext<DevHouseDbContext>(options =>
{
    var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");

    if(defaultConnection != null)
        options.UseMySQL(defaultConnection);
});
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options =>
{
   
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DevHouse API",
        Version = "v1",
        Description = "Api for DevHouseProject."
    });
    
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
