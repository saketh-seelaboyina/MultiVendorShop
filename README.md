# 🛒 MultiVendorShop

A modern **full-stack Multi-Vendor E-Commerce platform** built using **ASP.NET Core Web API**, **React (TypeScript/TSX)**, and **SQL Server** following **Clean Architecture** and enterprise-level backend practices.

---

# 🚀 Tech Stack

## 🔹 Backend

* ASP.NET Core Web API (.NET 8)
* Entity Framework Core
* SQL Server
* JWT Authentication
* Swagger / OpenAPI

## 🔹 Frontend

* React
* TypeScript (TSX)
* Axios
* React Router

## 🔹 Tools

* Visual Studio 2022
* SQL Server Management Studio (SSMS)
* Git & GitHub

---

# ✨ Features

✅ JWT Authentication & Role-Based Authorization
✅ Multi-role system (Admin, Vendor, Customer)
✅ Product CRUD Operations
✅ RESTful API Architecture
✅ Entity Framework Core + SQL Server
✅ Repository Pattern & Dependency Injection
✅ DTO Mapping & Layered Architecture
✅ Async/Await & LINQ Query Filtering
✅ Swagger API Testing & Documentation
✅ React Frontend Integration using TSX
✅ Clean Architecture & SOLID Principles

---

# 🏗️ Project Architecture

```text
MultiVendorShop
│
├── MultiVendorShop.Domain
│   ├── Entities
│   ├── Interfaces
│   └── ValueObjects
│
├── MultiVendorShop.Application
│   ├── DTOs
│   ├── Interfaces
│   └── Services
│
├── MultiVendorShop.Infrastructure
│   ├── Data
│   ├── Repositories
│   └── EF Core Configurations
│
└── MultiVendorShop.Api
    ├── Controllers
    ├── Authentication
    └── Program.cs
```

---

# 🧠 Concepts Practiced

This project was built to practice real-world software engineering concepts:

* JWT Authentication
* Role-Based Authorization
* SOLID Principles
* Dependency Injection
* Repository Pattern
* Interfaces & Abstraction
* Encapsulation
* Generic Collections
* IEnumerable vs IQueryable
* Async / Await
* LINQ Query Filtering
* DTO Mapping
* Entity Framework Core
* SQL Server Integration
* Swagger/OpenAPI
* REST API Design
* React TypeScript Integration

---

# 🔐 Authentication & Authorization

The application uses **JWT Bearer Authentication**.

### 👥 Roles

* Admin
* Vendor
* Customer

### 🔒 Access Rules

| Feature         | Admin | Vendor | Customer |
| --------------- | ----- | ------ | -------- |
| View Products   | ✅     | ✅      | ✅        |
| Create Products | ✅     | ✅      | ❌        |
| Update Products | ✅     | ✅      | ❌        |
| Delete Products | ✅     | ❌      | ❌        |

---

# 📦 API Endpoints

## 🔑 Auth APIs

| Method | Endpoint             | Description                 |
| ------ | -------------------- | --------------------------- |
| POST   | `/api/Auth/register` | Register new user           |
| POST   | `/api/Auth/login`    | Login and receive JWT token |

---

## 🛍️ Product APIs

| Method | Endpoint             | Description       |
| ------ | -------------------- | ----------------- |
| GET    | `/api/Products`      | Get all products  |
| GET    | `/api/Products/{id}` | Get product by ID |
| POST   | `/api/Products`      | Create product    |
| PUT    | `/api/Products/{id}` | Update product    |
| DELETE | `/api/Products/{id}` | Delete product    |

---

# ⚙️ Getting Started

## 1️⃣ Clone Repository

```bash
git clone https://github.com/saketh-seelaboyina/MultiVendorShop.git
```

---

## 2️⃣ Backend Setup

### Update Connection String

Open:

```text
MultiVendorShop.Api/appsettings.json
```

Update:

```json
"ConnectionStrings": {
  "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION"
}
```

---

## 3️⃣ Apply Database Migrations

Open **Package Manager Console**:

```powershell
Update-Database
```

---

## 4️⃣ Run Backend

```bash
dotnet run
```

Swagger URL:

```text
https://localhost:<port>/swagger
```

---

# ⚛️ Frontend Setup

```bash
cd multi-vendor-shop-frontend
npm install
npm run dev
```

---

# 🧪 Swagger Testing

Swagger UI is integrated for testing APIs.

### Example Flow

1. Register user
2. Login user
3. Copy JWT token
4. Authorize Swagger
5. Test protected APIs

---

# 🔄 Query Filtering Example

Supports filtering using:

```http
GET /api/Products?search=phone&minPrice=100&maxPrice=1000
```

This demonstrates:

* IQueryable
* LINQ
* Dynamic filtering
* SQL query optimization

---

# 🎯 Future Enhancements

* Refresh Tokens
* OAuth (Google / Microsoft Login)
* Payment Gateway Integration
* Shopping Cart & Orders
* Product Image Uploads
* Admin Dashboard
* Docker Deployment
* CI/CD Pipeline

---

# 📸 Screenshots

*Add Swagger / UI screenshots here later.*

---

# 👨‍💻 Author

## Saketh Seelaboyina

🔗 GitHub:
[https://github.com/saketh-seelaboyina](https://github.com/saketh-seelaboyina)

---

# ⭐ Support

If you found this project useful, consider giving it a ⭐ on GitHub.
