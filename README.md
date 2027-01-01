# InventoryManagement.API

InventoryManagement.API is a RESTful Web API developed with ASP.NET Core. The project focuses on managing products and categories, with data stored in a SQL Server database using Entity Framework Core.

I built this project to improve my understanding of backend development, working with databases, and designing RESTful API endpoints.

## Technologies Used

- C# / ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- DTOs and Data Annotations for validation
- OpenAPI / Scalar for API documentation and testing

## Features

### Categories
- Create a new category
- Get all categories
- Get a category by ID
- Update an existing category
- Delete a category
- Get products by category name

### Products
- Create a new product
- Get all products
- Get a product by ID
- Update product information
- Delete a product

## Getting Started

Follow these steps to run the project locally.

**1. Clone the repository**

```bash
git clone <repo-url>
cd InventoryManagement.API
```

**2. Configure the database**

Update the connection string in `appsettings.json` to match your SQL Server configuration.

You can also use User Secrets or environment variables to store your connection string.

**3. Restore dependencies**

```bash
dotnet restore
```

**4. Apply database migrations**

```bash
dotnet ef database update
```

**5. Run the application**

```bash
dotnet run
```

Once the application is running, open Scalar in your browser to explore and test the available endpoints.

```text
https://localhost:7109/scalar/v1
```

The port may be different depending on your local configuration.

## API Endpoints

### Categories

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Categories` | Get all categories |
| GET | `/api/Categories/{id}` | Get category by ID |
| POST | `/api/Categories` | Create a category |
| PUT | `/api/Categories/{id}` | Update a category |
| DELETE | `/api/Categories/{id}` | Delete a category |
| GET | `/api/Categories/by-name/{categoryName}/products` | Get products by category name |

### Products

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Products` | Get all products |
| GET | `/api/Products/{id}` | Get product by ID |
| POST | `/api/Products` | Create a product |
| PUT | `/api/Products/{id}` | Update a product |
| DELETE | `/api/Products/{id}` | Delete a product |

## Future Improvements

There are a few things I plan to improve in the next version:

- Move business logic into a separate Service layer using interfaces and implementations.
- Add centralized exception handling with custom middleware or ProblemDetails.
- Write unit tests for controllers and business logic.

## Project Status

This project is currently focused on the core CRUD functionality for products and categories. More improvements will be added as I continue working on it.
