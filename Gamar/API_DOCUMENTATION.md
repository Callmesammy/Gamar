# 🚀 GAMAR E-COMMERCE API - COMPLETE DOCUMENTATION

## 📋 Overview

**Gamar API** is a production-ready, clean architecture e-commerce API built with .NET 10, featuring:

- ✅ Complete CRUD operations for Products and Categories
- ✅ JWT Bearer Authentication & Authorization
- ✅ Advanced filtering, searching, and pagination
- ✅ Global exception handling with standardized responses
- ✅ Entity Framework Core with SQL Server
- ✅ Soft delete pattern with global query filters
- ✅ AutoMapper for DTO transformations
- ✅ FluentValidation for input validation
- ✅ Swagger/OpenAPI documentation
- ✅ Database seeding with sample data

---

## 🔑 Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server (local or remote)
- Visual Studio 2022 or VS Code

### Installation & Setup

1. **Clone/Open the Project**
   ```bash
   # Navigate to project directory
   cd Gamar
   ```

2. **Update Connection String** (if needed)
   - Edit `appsettings.json`
   - Update `ConnectionStrings.DefaultConnection` with your SQL Server instance

3. **Build the Solution**
   ```bash
   dotnet build
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

5. **Access Swagger UI**
   - Navigate to: `https://localhost:5001` (or your configured port)
   - Swagger UI will display all available endpoints

---

## 🔐 Authentication

### Generating JWT Tokens

All protected endpoints require a Bearer token.

#### Step 1: Get Token
**POST** `/api/auth/token`

**Request Body:**
```json
{
  "userId": "user123",
  "userName": "John Doe"
}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "tokenType": "Bearer",
    "expiresIn": 3600
  },
  "message": "Token generated successfully.",
  "statusCode": 200,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Step 2: Use Token
Add the token to request headers:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

#### Step 3: Validate Token
**POST** `/api/auth/validate`

Validates if your token is still active.

---

## 📦 API Endpoints

### Products Endpoints

#### Get All Products (Paginated)
```
GET /api/products
```

**Query Parameters:**
- `pageNumber` (int, default: 1) - Page number
- `pageSize` (int, default: 10) - Items per page

**Response:**
```json
{
  "success": true,
  "data": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "name": "Laptop",
      "description": "High-performance laptop",
      "price": 1299.99,
      "stock": 15,
      "isActive": true,
      "categoryId": "550e8400-e29b-41d4-a716-446655440001",
      "categoryName": "Electronics",
      "createdAt": "2024-01-15T10:00:00Z",
      "updatedAt": "2024-01-15T10:00:00Z"
    }
  ],
  "message": "Products retrieved successfully.",
  "statusCode": 200
}
```

#### Get Product by ID
```
GET /api/products/{id}
```

**Response:** Single product object (same structure as above)

#### Search Products
```
GET /api/products/search/{searchTerm}
```

**Example:**
```
GET /api/products/search/laptop
```

#### Get Products by Category
```
GET /api/products/category/{categoryId}
```

#### Create Product
```
POST /api/products
Authorization: Bearer {token}
```

**Request Body:**
```json
{
  "name": "Wireless Mouse",
  "description": "Ergonomic wireless mouse",
  "price": 29.99,
  "stock": 50,
  "categoryId": "550e8400-e29b-41d4-a716-446655440001",
  "isActive": true
}
```

**Response:** 201 Created with product object

#### Update Product
```
PUT /api/products/{id}
Authorization: Bearer {token}
```

**Request Body:** (all fields optional)
```json
{
  "name": "Updated Wireless Mouse",
  "price": 34.99
}
```

#### Delete Product (Soft Delete)
```
DELETE /api/products/{id}
Authorization: Bearer {token}
```

---

### Categories Endpoints

#### Get All Categories
```
GET /api/categories
```

#### Get Category by ID
```
GET /api/categories/{id}
```

#### Create Category
```
POST /api/categories
Authorization: Bearer {token}
```

**Request Body:**
```json
{
  "name": "New Category",
  "description": "Category description",
  "isActive": true
}
```

#### Update Category
```
PUT /api/categories/{id}
Authorization: Bearer {token}
```

#### Delete Category (Soft Delete)
```
DELETE /api/categories/{id}
Authorization: Bearer {token}
```

---

## 🔄 Response Format

All responses follow a standardized format:

### Success Response
```json
{
  "success": true,
  "data": { /* actual data */ },
  "message": "Operation successful",
  "statusCode": 200,
  "errors": null,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### Error Response
```json
{
  "success": false,
  "data": null,
  "message": "Resource not found",
  "statusCode": 404,
  "errors": ["Product with ID not found"],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### Validation Error Response
```json
{
  "success": false,
  "data": null,
  "message": "Validation failed",
  "statusCode": 422,
  "errors": [
    "'Name' is required.",
    "'Price' must be greater than 0"
  ],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

---

## ⚠️ Error Codes

| Code | Error Type | Description |
|------|-----------|-------------|
| 200 | Success | Request successful |
| 201 | Created | Resource created successfully |
| 400 | Bad Request | Invalid input or missing fields |
| 401 | Unauthorized | Missing or invalid authentication token |
| 404 | Not Found | Resource not found |
| 409 | Conflict | Resource already exists (duplicate name) |
| 422 | Validation Error | Input validation failed |
| 500 | Internal Server Error | Server error occurred |

---

## 🗄️ Database Schema

### Categories Table
```sql
- Id (GUID, Primary Key)
- Name (nvarchar(100), Unique when not deleted)
- Description (nvarchar(500), nullable)
- IsActive (bit, default: true)
- CreatedAt (datetime2)
- UpdatedAt (datetime2)
- IsDeleted (bit, default: false, soft delete flag)
```

### Products Table
```sql
- Id (GUID, Primary Key)
- Name (nvarchar(200), Unique when not deleted)
- Description (nvarchar(1000), nullable)
- Price (decimal(18,2))
- Stock (int)
- IsActive (bit, default: true)
- CategoryId (GUID, Foreign Key)
- CreatedAt (datetime2)
- UpdatedAt (datetime2)
- IsDeleted (bit, default: false, soft delete flag)
```

---

## 🔧 Configuration

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=GamarDB;Trusted_Connection=true;TrustServerCertificate=true;"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-here",
    "Issuer": "GamarAPI",
    "Audience": "GamarAPIUsers",
    "ExpirationMinutes": 60
  }
}
```

### Environment-Specific Configuration

- **Development:** Uses local SQL Server
- **Production:** Update connection string and JWT secret key

---

## 📚 Example Workflows

### Complete Workflow: Create and Retrieve Products

1. **Get Authentication Token**
   ```bash
   curl -X POST https://localhost:5001/api/auth/token \
     -H "Content-Type: application/json" \
     -d '{"userId":"admin","userName":"Admin User"}'
   ```

2. **Create a Category**
   ```bash
   curl -X POST https://localhost:5001/api/categories \
     -H "Authorization: Bearer YOUR_TOKEN" \
     -H "Content-Type: application/json" \
     -d '{"name":"Electronics","description":"Electronic devices"}'
   ```

3. **Create a Product**
   ```bash
   curl -X POST https://localhost:5001/api/products \
     -H "Authorization: Bearer YOUR_TOKEN" \
     -H "Content-Type: application/json" \
     -d '{"name":"Laptop","price":1299.99,"stock":10,"categoryId":"CATEGORY_ID"}'
   ```

4. **Search Products**
   ```bash
   curl https://localhost:5001/api/products/search/laptop
   ```

5. **Get Paginated Results**
   ```bash
   curl "https://localhost:5001/api/products?pageNumber=1&pageSize=10"
   ```

---

## 🏗️ Architecture

```
Gamar (Presentation Layer)
├── Controllers
│   ├── ProductsController
│   ├── CategoriesController
│   └── AuthController
└── Middleware
    └── GlobalExceptionMiddleware

Application Layer
├── DTOs (Data Transfer Objects)
├── Validators (FluentValidation)
├── Mappings (AutoMapper Profiles)
├── Services (Business Logic Interfaces)
└── Common (Utilities & Response Wrappers)

Infrastructure Layer
├── DbContext (Entity Framework Core)
├── Repositories (Data Access)
├── Services (Business Logic Implementation)
└── Extensions (DI & Initialization)

Domain Layer
├── Entities (Domain Models)
├── Exceptions (Custom Exceptions)
└── Interfaces (Repository Contracts)
```

---

## 🚀 Deployment

### Docker Support (Optional)

Create a `Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet build "Gamar/Gamar.csproj" -c Release

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /src/Gamar/bin/Release/net10.0/publish .
EXPOSE 80 443
ENTRYPOINT ["dotnet", "Gamar.dll"]
```

### Azure Deployment

Deploy to Azure App Service or Azure Container Registry for production use.

---

## 📊 Performance Features

- ✅ Async/await patterns throughout
- ✅ Connection pooling via EF Core
- ✅ Connection retry policy (3 retries, 10-second delay)
- ✅ Efficient pagination (skip/take in LINQ)
- ✅ Indexed database queries
- ✅ Query filtering before data retrieval

---

## 🔒 Security Best Practices

1. **JWT Security**
   - Change `SecretKey` in production
   - Use strong, random secret keys
   - Set appropriate token expiration

2. **HTTPS**
   - Always use HTTPS in production
   - Enforce HTTPS redirection

3. **SQL Injection Prevention**
   - Uses parameterized queries via EF Core
   - No raw SQL in business logic

4. **CORS Configuration** (if needed)
   ```csharp
   services.AddCors(options => {
       options.AddPolicy("AllowSpecificOrigin", builder => {
           builder.WithOrigins("https://yourdomain.com")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
       });
   });
   ```

---

## 📞 Support & Troubleshooting

### Common Issues

**Issue:** "Database connection timeout"
- **Solution:** Verify SQL Server is running, check connection string

**Issue:** "Token expired"
- **Solution:** Generate a new token using `/api/auth/token`

**Issue:** "Migration failed"
- **Solution:** Ensure database exists or drop and recreate

---

## 📝 Version History

- **v1.0.0** (2024-01-15) - Initial release with full CRUD, authentication, and filtering

---

**Gamar API is production-ready! 🎉**

For updates and issues, check the repository or contact support.
