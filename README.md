# Restaurant Management System

## Project Overview

The **Restaurant Management System** is a RESTful Web API developed using ASP.NET Core (.NET 10). The system is designed to manage restaurant operations, including users, customers, menu items, categories, reservations, orders, restaurant tables, and payments.

The project follows a layered architecture and applies software engineering best practices to provide a maintainable, secure, and scalable application.

## Technologies Used

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- C#
- LINQ
- Dependency Injection
- Repository Pattern
- Unit of Work Pattern
- JWT Authentication
- Role-Based Authorization
- Swagger / OpenAPI
- Postman

## Architecture

The solution is organized into four main layers:

1. **RestaurantManagement.API**
   - API Controllers
   - HTTP Requests and Responses
   - Middleware Configuration
   - Application Configuration

2. **RestaurantManagement.Core**
   - Domain Entities
   - DTOs
   - Repository Interfaces
   - Service Interfaces

3. **RestaurantManagement.DataAccess**
   - Database Context
   - Entity Framework Core Configurations
   - Database Migrations
   - Repository Implementations

4. **RestaurantManagement.Infrastructure**
   - Business Logic
   - Service Implementations
   - Unit of Work Implementation

## Main Features

- User Registration and Login
- JWT Authentication
- Refresh Token Management
- Role-Based Authorization (Admin, Employee, Customer)
- Secure Password Hashing
- Category Management
- Menu Item Management
- Customer Management
- Restaurant Table Management
- Reservation Management
- Order Management
- Order Item Management
- Payment Management
- CRUD Operations
- Searching and Filtering
- Sorting
- Pagination
- Input Validation
- Logging
- Global Exception Handling Middleware

## Database

The application uses SQL Server with Entity Framework Core Code First.

The database includes entities such as:

- Users
- Roles
- UserRoles
- Categories
- MenuItems
- Customers
- RestaurantTables
- Reservations
- Orders
- OrderItems
- Payments

The database uses primary keys, foreign keys, relationships, constraints, migrations, and seed data.

## Prerequisites

Before running the project, make sure you have installed:

- Visual Studio 2022 or later
- .NET 10 SDK
- SQL Server or SQL Server LocalDB
- Postman (optional, for API testing)

## Installation and Setup

### 1. Clone the Repository

```bash
git clone https://github.com/Abdasasfeh/RestaurantManagementSystem.git
```

### 2. Open the Solution

Open the solution file in Visual Studio.

### 3. Configure the Database

Update the connection string in `appsettings.json` according to your SQL Server configuration.

### 4. Configure JWT Secret

The JWT signing key is stored securely using ASP.NET Core User Secrets and should not be committed to source control.

Configure the required JWT settings before running the application.

### 5. Apply Database Migrations

Open the Package Manager Console in Visual Studio, select the DataAccess project as the default project, and execute:

```powershell
Update-Database
```

### 6. Run the Application

Set `RestaurantManagement.API` as the startup project and run the application.

## API Documentation

Swagger is available at:

```text
https://localhost:7291/swagger
```

Swagger provides interactive API documentation and allows users to test the available endpoints.

## API Testing

The project includes a Postman Collection containing API requests and tests for the main application features, including authentication and token refresh.

## Security

The application implements:

- JWT-based authentication.
- Role-based access control.
- Password hashing.
- Secure storage of JWT signing keys using User Secrets.
- Refresh token management.

Sensitive credentials and secrets should never be committed to the repository.

## Project Presentation

The repository also includes the project presentation document:

`RestaurantManagementSystem_Presentation.docx`

## Author

Developed as a Final Project for the .NET Core Beginner Course.

---

**Restaurant Management System – ASP.NET Core Web API (.NET 10)**
