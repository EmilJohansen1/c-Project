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
using DevHouseDomain.JWT;


var builder = WebApplication.CreateBuilder(args);

var jwtSettings = new JwtSettings();
builder.Configuration.GetSection("JwtSettings").Bind(jwtSettings);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        containerBuilder.RegisterInstance(jwtSettings).As<JwtSettings>().SingleInstance();


        containerBuilder.RegisterType<DeveloperRepository>().As<IDeveloperRepository>().SingleInstance();
        containerBuilder.RegisterType<DeveloperService>().As<IDeveloperService>().SingleInstance();
        
        containerBuilder.RegisterType<RolesRepository>().As<IRoleRepository>().SingleInstance();
        containerBuilder.RegisterType<RolesService>().As<IRoleServices>().SingleInstance();
        
        containerBuilder.RegisterType<TeamsRepository>().As<ITeamRepository>().SingleInstance();
        containerBuilder.RegisterType<TeamsService>().As<ITeamServices>().SingleInstance();

        containerBuilder.RegisterType<ProjectTypesRepository>().As<IProjectTypeRepository>().SingleInstance();
        containerBuilder.RegisterType<ProjectTypesService>().As<IProjectTypesServices>().SingleInstance();

        containerBuilder.RegisterType<ProjectRepository>().As<IProjectRepository>().SingleInstance();
        containerBuilder.RegisterType<ProjectsService>().As<IProjectService>().SingleInstance();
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
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey ?? ""))
    };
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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
