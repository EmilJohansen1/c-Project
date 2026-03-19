[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/OHGrYxj0)
[![Open in Visual Studio Code](https://classroom.github.com/assets/open-in-vscode-2e0aaae1b6195c2367325f4f02e2d04e9abb55f0b24a779b69b11b9e10269abc.svg)](https://classroom.github.com/online_ide?assignment_repo_id=23152484&assignment_repo_type=AssignmentRepo)

![](http://images.restapi.co.za/pvt/Noroff-64.png)
# Noroff
## Back-end Development Year 2
### BET - Course Assignment 

Classroom repository for Noroff back-end development 2 - BET Course Assignment.

Instruction for the course assignment is in the LMS (Moodle) system of Noroff.
[https://lms.noroff.no](https://lms.noroff.no)

![](http://images.restapi.co.za/pvt/important_icon.png)

You will not be able to make any submission after the deadline of the course assignment. Make sure to make all your commit **BEFORE** the deadline

![](http://images.restapi.co.za/pvt/help_small.png)

If you are unsure of any instructions for the course assignment, contact out to your teacher on **Microsoft Teams**.

**REMEMBER** Your Moodle LMS submission must have your repository link **AND** your Github username in the text file.

---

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