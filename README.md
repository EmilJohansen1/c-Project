#Application setup instructions
After accessing this file, in the terminal go to src/devHouseApi and do dotnet restore to restore the dependencies,
do the same for src/DevHouseApplication, DevHouseDomain and DevHouseInfrastructure.

#Instructions to run the application

dotnet run --project src/DevHouseApi  To run the api, or be in the folder src/DevHouseApi and just run dotnet run
The api will start and swagger will be available.

#Instructions to create needed Migrations
To create a new migration ruun this command in the terminal :
    dotnet ef migrations add InitialCreate --project src/DevHouseInfrastrucutre --startup-project src/DevHouseApi --output-dir Migrations

and to apply the migrations to the database you need to run :
    dotnet ef database update --project src/DevHouseInfrastructure --startup-project src/devHouseApi

#Connection String structure for MySQL Database connection
 "ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=devhouse;user=root;password=Password1234"
 }


#Additional external libraries/packages used
 - Entity Framework Core
 - MySql.EntityFrameworkCore
 - Swashbuckle.AspNetCore
 - Microsoft.AspNetCore.Authentication.JwtBearer
 - System.IdentityModel.Tokens.Jwt
 - Autofac
 - Autofac.Extensions.DependencyInjection
 - Microsoft.AspNetCore.OpenApi
