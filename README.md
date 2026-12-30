# InventoryManagement.API

A RESTful Web API built with ASP.NET Core and Entity Framework Core for managing inventory data, including categories and products.

## Tech Stack
* .NET / ASP.NET Core Web API
* Entity Framework Core
* DTOs and model validation
* Scalar / OpenAPI (for interactive API testing)

## Features
* **Categories:** Full CRUD support — create, list all, get by ID, update (`PUT`), and delete (`DELETE`).
* **Products:** Full CRUD support — create, list all, get by ID, update (`PUT`), and delete (`DELETE`).
* **Products by Category Name:** Filter and retrieve all products belonging to a specific category using its name.

## Getting Started

1. Clone the repository:
   ```bash
   git clone <repo-url>
   cd InventoryManagement.API
   ```
2. Configure your database connection string in `appsettings.json` (or use User Secrets / Environment Variables).
3. Restore packages and apply database migrations:
   ```bash
   dotnet restore
   dotnet ef database update
   ```
4. Run the application:
   ```bash
   dotnet run
   ```
5. Open the Scalar API documentation in your browser (for example, `https://localhost:7109/scalar/v1` — update the port if needed).

## Main Endpoints

### Categories
* `GET /api/Categories` — Get all categories
* `GET /api/Categories/{id}` — Get a category by ID
* `POST /api/Categories` — Create a new category
* `PUT /api/Categories/{id}` — Update an existing category
* `DELETE /api/Categories/{id}` — Delete a category
* `GET /api/Categories/by-name/{categoryName}/products` — Get all products by category name

### Products
* `GET /api/Products` — Get all products
* `GET /api/Products/{id}` — Get a product by ID
* `POST /api/Products` — Create a new product
* `PUT /api/Products/{id}` — Update an existing product
* `DELETE /api/Products/{id}` — Delete a product

## Roadmap (v2)
* Refactor business logic into a Service/Interface layer (`IProductService`, `ProductService`)
* Add centralized exception handling (`ExceptionMiddleware` / `ProblemDetails`)
* Write unit tests
