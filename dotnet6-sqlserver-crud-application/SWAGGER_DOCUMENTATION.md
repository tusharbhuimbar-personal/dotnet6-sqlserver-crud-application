# CRUD API Documentation

## Overview
This .NET 8 CRUD Web API project includes comprehensive Swagger/OpenAPI documentation with interactive testing capabilities. The API provides full CRUD operations for user management with Azure SQL Database integration.

## Accessing Swagger UI

### Development Environment
- **URL**: `http://localhost:9080/swagger`
- **Alternative**: When you run the project, it will automatically launch Swagger UI in your browser

### Production Environment
- **URL**: `http://localhost:9080/swagger` (also available in production for this configuration)

## Features Added

### 1. Technology Stack
- **Framework**: .NET 8 Web API
- **Database**: Azure SQL Database with Entity Framework Core 8.0.20
- **Documentation**: Swashbuckle.AspNetCore v6.8.1
- **Mapping**: AutoMapper 11.0.1
- **Architecture**: Clean Architecture with services and DTOs

### 2. Swagger Configuration
- **Interactive UI**: Test API endpoints directly from the browser
- **OpenAPI Specification**: Auto-generated API documentation with comprehensive details
- **XML Comments**: Detailed descriptions for all endpoints and models
- **Response Types**: Documented HTTP status codes and response schemas
- **Request Examples**: Sample data for better understanding

### 3. API Endpoints Documented

#### Users Controller (`/api/v1/users`)
- **GET** `/api/v1/users` - Get all users
- **GET** `/api/v1/users/{id}` - Get user by ID
- **POST** `/api/v1/users` - Create new user
- **PUT** `/api/v1/users/{id}` - Update existing user
- **DELETE** `/api/v1/users/{id}` - Delete user

### 4. Data Models

#### User Entity
- **Id**: Unique identifier (auto-generated)
- **FirstName**: User's first name
- **LastName**: User's last name  
- **Email**: User's email address

#### Request Models
- **CreateRequest**: Model for creating new users
  - FirstName (required)
  - LastName (required)
  - Email (required, valid email format)

- **UpdateRequest**: Model for updating existing users
  - FirstName (optional)
  - LastName (optional)
  - Email (optional, valid email format)

#### Response Format
- **Success Responses**: Returns user data or success message
- **Error Responses**: Handled by global error middleware with consistent format

## How to Use

1. **Start the Application**:
   ```bash
   dotnet run
   ```

2. **Open Swagger UI**:
   - Navigate to `http://localhost:9080/swagger`
   - The browser should open automatically when using Visual Studio/VS Code

3. **Test API Endpoints**:
   - Click on any endpoint to expand it
   - Click "Try it out" button
   - Fill in the required parameters
   - Click "Execute" to test the API

4. **View Responses**:
   - See the actual response data
   - Check response codes and headers
   - Copy curl commands for external testing

## Project Architecture

### Configuration
- **Target Framework**: .NET 8
- **Database**: Azure SQL Database with automatic migrations
- **Swagger**: Comprehensive API documentation with XML comments
- **CORS**: Enabled for React.js frontend integration
- **Error Handling**: Global middleware for consistent error responses

### Key Features
- **Automatic Database Migration**: Creates tables and applies schema changes on startup
- **Lowercase Naming Convention**: EF Core configured with `UseLowerCaseNamingConvention()`
- **Service Layer Pattern**: Clean separation of concerns with interfaces
- **AutoMapper Integration**: Automatic mapping between entities and DTOs
- **Comprehensive Documentation**: XML comments on all endpoints for Swagger
- **Response Type Attributes**: Proper HTTP status code documentation

## Development Guidelines

### Adding New Endpoints
1. Create entity in `Entities/` folder
2. Add corresponding DbSet in `DataContext`
3. Create request/response models in `Models/` folder
4. Implement service interface and service class
5. Create controller with comprehensive XML documentation
6. Register service in `Program.cs` using `AddScoped`
7. Test endpoints via Swagger UI

### Best Practices
- **Always add XML documentation** for Swagger generation
- **Use `ProducesResponseType` attributes** for proper API documentation
- **Follow RESTful conventions** for endpoint design
- **Implement proper error handling** using existing middleware
- **Use service layer pattern** for business logic
- **Apply AutoMapper** for entity-to-DTO mapping

## Database Configuration
- **Connection String**: Configured in `appsettings.json`
- **Provider**: Azure SQL Database via Entity Framework Core 8.0.20
- **Migration Strategy**: Automatic migration on application startup
- **Naming Convention**: Lowercase table and column names via EFCore.NamingConventions

## Benefits
- **Interactive Testing**: Test APIs directly from Swagger UI
- **Comprehensive Documentation**: Auto-generated, always current
- **Team Collaboration**: Shared API contract for frontend development
- **Error Consistency**: Global error handling with consistent response format
- **Development Speed**: Quick endpoint testing and validation
2. **Add Authentication**: Implement JWT/OAuth and document in Swagger
3. **API Versioning**: Enhance versioning documentation
4. **Response Examples**: Add more detailed response examples
5. **Error Handling**: Document error response models

Your API now has professional-grade documentation and testing capabilities!