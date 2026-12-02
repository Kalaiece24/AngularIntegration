# Angular Integration – ASP.NET Core Web API

## Project Overview

This project is an ASP.NET Core Web API application developed using .NET 10.

It demonstrates a layered architecture with separate Business and Data Access layers. The backend provides Employee Management functionality and is designed for future Angular frontend integration.

## Technologies Used

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- LINQ
- Serilog
- Dependency Injection
- Swagger / OpenAPI
- Visual Studio 2026

## Project Structure

The solution contains three projects:

- **AngularIntegration** – Main ASP.NET Core Web API project.
- **EmployeeMicroservice.Business** – Business logic and service layer.
- **EmployeeMicroservice.DataAccess** – Data access and repository layer.

## Features

- Employee CRUD Operations
- Partial Employee Update using PATCH API
- Entity Framework Core Integration
- Repository and Service Layer Architecture
- Dependency Injection
- Centralized Logging using Serilog
- Custom Logging Middleware
- SQL Server Database Integration
- RESTful API Development


## API Operations

- GET – Retrieve employees
- GET by ID – Retrieve an employee by ID
- POST – Create a new employee
- PUT – Update employee details
- PATCH - Partially update an existing employee
- DELETE – Delete an employee

## Future Enhancements

- Angular Frontend Integration
- Independent Microservice Integration
- Deployment and CI/CD

## Author
Kalaiyarasan S
