# E-Commerce API

A simple ASP.NET Core Web API for managing an e-commerce system with customers, products, and orders.

## 🔧 Setup

### 1. Update Database Connection String

Before running the project, update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=ECommerce;Trusted_Connection=true;TrustServerCertificate=true"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance name (e.g., `localhost` or `.`).

### 2. Run the Project

Open a terminal and navigate to the project directory, then run these commands:

```bash
# Navigate to the project directory
cd e-commerce_API

# Update the database
dotnet ef database update

# Run the application
dotnet watch run
```

The API will be available at: **https://localhost:7017/**

Swagger documentation will open automatically at: **https://localhost:7017/swagger**

---

## 📚 API Endpoints

### 👥 Customers

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/customers` | Get all customers |
| `GET` | `/api/customers/{id}` | Get customer by ID |
| `POST` | `/api/customers` | Create a new customer |

**Create Customer Example:**
```json
{
  "name": "John Doe",
  "email": "john@example.com",
  "phone": "1234567890"
}
```

---

### 🛍️ Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/products` | Get all products |
| `GET` | `/api/products/{id}` | Get product by ID |
| `POST` | `/api/products` | Create a new product |
| `PUT` | `/api/products/{id}` | Update a product |
| `DELETE` | `/api/products/{id}` | Delete a product |

**Create Product Example:**
```json
{
  "name": "Laptop",
  "description": "High-performance laptop",
  "price": 1299.99,
  "stock": 50
}
```

---

### 📦 Orders

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/orders/{id}` | Get order details |
| `POST` | `/api/orders` | Create a new order |
| `PATCH` | `/api/orders/{id}/status` | Update order status to next stage |

**Create Order Example:**
```json
{
  "customerId": 1,
  "orderItems": [
    {
      "productId": 1,
      "quantity": 2
    },
    {
      "productId": 2,
      "quantity": 1
    }
  ]
}
```

**Order Status Flow:**
- `Pending` → `Paid` → `Processing` → `Shipped` → `Delivered`

Each call to `PATCH /api/orders/{id}/status` moves the order to the next stage.

---

## 🎯 Features

- ✅ **Repository Pattern** with Unit of Work
- ✅ **Data Transfer Objects (DTOs)** for clean API contracts
- ✅ **Data Validation** using annotations
- ✅ **Stock Management** - Automatic stock deduction on order creation
- ✅ **Order Status Progression** - Sequential status updates
- ✅ **AsNoTracking** for optimized read operations
- ✅ **Swagger Documentation** - Interactive API testing

---

## 🗂️ Project Structure

```
e-commerce_API/
├── Controllers/        # API Controllers
├── Models/            # Entity Models
├── DTOs/              # Data Transfer Objects
├── Repositories/      # Repository Pattern Implementation
│   └── Interfaces/    # Repository Interfaces
├── Data/              # Database Context
└── Program.cs         # Application Entry Point
```

---

## 💡 Notes

- Orders automatically calculate total price based on product prices
- Stock is deducted when orders are created
- Orders cannot be updated once they reach "Delivered" status
- Email addresses must be unique for customers
- Product names must be unique

---

## 🚀 Technologies Used

- ASP.NET Core 9.0
- Entity Framework Core
- SQL Server
- Swagger/OpenAPI

