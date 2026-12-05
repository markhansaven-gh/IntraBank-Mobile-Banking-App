# IntraBank

IntraBank is my mock up mobile banking app that is serving as my final portfolio project for Harrisburg Area Community College. 

## Repository Structure

- `IntraBank-Backend` contains the ASP.NET Core Web API.
- `IntraBank-Frontend` contains the Angular application.

## Features

- /admin endpoint allows you to modify data by adding bank accounts (personal or savings) to user accounts.
- /login with authentication, which when logged in gets you a JWT token which stores to sessionStorage.
- /overview for viewing your useraccounts bankaccounts.
- /transactions for viewing your bankaccounts transactions.

## Run the Backend

```bash
cd IntraBank-Backend
dotnet run
```

## Tools Used

- VS Code
- ASP.NET Core with Controllers / WebAPI
- Postman
- Angular
- Firefox Dev Tools

## The Creation Process

    The project is meant to demonstrate what I've learned throughout attending HACC. 
I also pick ASP.NET Core as I have my previous experience before going back to college
in C#, mainly in collaborating on video games (I've shipped an Xbox video game using Unity). 

   The process of creating the app included creating the first design document, 
then generating an ERD diagram and starting to lay out the models. 

   Then I performed the first migration to the database, and generated the seeding 
script so I had test data within the database to sandbox with. The database software
I used for this project is Microsoft SQL Server. 

   After writing out the models and making sure they have the correct attributes
and restrictions, I worked on a CRUD Controller class for each model.

   After the CRUD Controllers were created, I ran Postman to test the endpoints. 
The protocol I used for this project was http. This is of course Create: HttpPost, 
Read: HttpGet, Update: HttpPut, and Delete: HttpDelete.

   From there, I started to create the front end using Angular. Much of the front end 
as I had limited time and was working solo for this project that's traditionally a 
team endeavor, was created using agentic AI assistance, although I have made sure
to understand every part that the agent output. 

## AI Disclosure

   Throughout the project, I should note that any use of agentic AI I made sure to 
read through, understand how the code worked, and test.

## Other Comments

   This is a simple web app project, there are still quite a lot of features to implement
before it could be considered a scalable banking application. This is a simple app that
is a demonstration of a simple foundation for what could become something larger.
   
