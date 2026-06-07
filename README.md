# E-Commerce API

A complete, production-ready E-Commerce REST API built with **.NET 9**, **Entity Framework Core**, and **C#**. The project follows Clean Architecture (N-Tier) principles and incorporates modern API development best practices.

## 🚀 Features

- **N-Tier Architecture**: Divided into `API`, `Business`, `Data`, and `Common` layers.
- **Repository & Unit of Work Patterns**: Centralized and reusable database transactions.
- **Authentication & Authorization**: Full JWT Bearer token integration with Microsoft Identity, including Policy-Based Role Authorization (`Admin` & `User`).
- **Product & Category Management**: Complete CRUD operations, including pagination and filtering.
- **Shopping Cart System**: Add to cart, adjust quantity, remove items, and stock validation.
- **Order Processing**: Place orders seamlessly with automated stock decrement and cart clearing.
- **Image Uploads**: Secure file handling for product and category images.
- **Fluent Validation**: Automated DTO request validation.
- **Standardized API Responses**: The Result Pattern (`Result<T>`) is used across the entire application to ensure consistent HTTP responses.
- **Swagger / Scalar UI**: Modern API documentation using the `.NET 9` OpenAPI implementation with Scalar UI.

## 📂 Architecture Layers

1. **ECommerceAPI.API**: Controllers, configuration, dependency injection, and endpoints.
2. **ECommerceAPI.Business**: Business logic, services, and Fluent Validators.
3. **ECommerceAPI.Data**: EF Core DbContext, Entity models, Repositories, Unit of Work, and migrations.
4. **ECommerceAPI.Common**: Shared DTOs, query parameters, JWT configuration models, and Result wrappers.

## 🛠️ Technology Stack

- **Framework**: .NET 9.0
- **Database**: SQL Server
- **ORM**: Entity Framework Core 9.0
- **Authentication**: ASP.NET Core Identity & JWT
- **Validation**: FluentValidation
- **API Documentation**: Microsoft.AspNetCore.OpenApi + Scalar

## 🏃‍♂️ Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (LocalDB or Express)

### Setup Instructions

1. **Clone the repository**:
   ```bash
   git clone https://github.com/Youssefredaaa20/ECommerceAPI.git
   cd ECommerceAPI
   ```

2. **Update the Connection String**:
   Ensure the `DefaultConnection` in `ECommerceAPI.API/appsettings.json` points to your SQL Server instance.

3. **Run Migrations**:
   The project includes EF Core Migrations. If the database does not exist, run:
   ```bash
   dotnet ef database update --project ECommerceAPI.Data --startup-project ECommerceAPI.API
   ```

4. **Run the API**:
   The project is configured to automatically seed the database with an Admin user, a standard User, and dummy Products/Categories upon the first launch.
   ```bash
   cd ECommerceAPI.API
   dotnet run
   ```

5. **View API Documentation**:
   Once running, your browser should automatically open the API playground at:
   👉 `http://localhost:<port>/scalar/v1`

## 🔒 Default Seeded Accounts

- **Admin Account**:
  - **Email**: admin@ecommerce.com
  - **Password**: Admin123!
- **User Account**:
  - **Email**: user@ecommerce.com
  - **Password**: User123!

---
*Created by [Youssef Reda](https://github.com/Youssefredaaa20)*
