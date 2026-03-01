# FEATURE.MD — Product Management

## What It Does
Admins manage products. Users can browse and search them.

## Entity: Product
Inherits BaseEntity (Id, CreatedAt, UpdatedAt, IsDeleted)
- Name          string      required, max 100, must be unique
- Description   string      optional
- Price         decimal     required, cannot be negative
- Stock         int         default 0
- IsActive      bool        default true
- CategoryId    Guid        FK → Category

## Endpoints
| Method | Route                | Role    | Description          |
|--------|----------------------|---------|----------------------|
| POST   | /api/products        | Admin   | Create product       |
| PUT    | /api/products/{id}   | Admin   | Update product       |
| DELETE | /api/products/{id}   | Admin   | Soft delete          |
| GET    | /api/products        | Public  | Get all (paginated)  |
| GET    | /api/products/{id}   | Public  | Get single product   |


## DTOs
- CreateProductDto  (Name, Description, Price, Stock, CategoryId)
- UpdateProductDto  (same as Create, all optional)
- ProductResponseDto (all fields including Category name)

## Business Rules
- Name must be unique (throw ConflictException if duplicate)
- Price cannot be negative (FluentValidation)
- Delete is soft delete only
- Users only see IsActive = true products
- Admins see all products including inactive

## Steps to Build (in order)
1. Domain Entity
2. DTOs
3. IProductRepository interface
4. ProductRepository (EF Core)
5. IProductService interface + ProductService
6. FluentValidation for Create and Update
7. AutoMapper profile
8. Register all in DI (Program.cs / extension method) 
9. ProductsController
10. Test in Swagger