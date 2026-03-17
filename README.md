# 🚀 Employee Management System | .NET 10 Clean Architecture

![Backend](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet)
![Database](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-Clean-success?style=for-the-badge)
![License](https://img.shields.io/badge/Maintained%3F-yes-green.svg?style=for-the-badge)

An advanced, production-ready **Full-Stack Management System** built using the latest **.NET 10** technologies. This project demonstrates high-level software engineering patterns, focusing on scalability, maintainability, and data integrity.

---

## 🏗️ Architectural Blueprint

This project is built on **Clean Architecture** (Onion Architecture) principles, ensuring that the core business logic is completely decoupled from external frameworks.

| Layer | Responsibility |
| :--- | :--- |
| **01. Domain** | Core Entities, Value Objects, and Domain Logic. |
| **02. Application** | Business Rules, DTOs, and Service Interfaces. |
| **03. Infrastructure** | EF Core, PostgreSQL Persistence, Repositories implementation. |
| **04. Presentation (API)** | RESTful Endpoints, Middleware, and Dependency Injection. |

---

## 🔥 Pro Features

- **✅ Repository Pattern & Unit of Work:** Unified data access layer with transaction management.
- **🛡️ Business Guardrails:** Specialized logic to prevent deleting Departments that contain active Employees.
- **🔍 Advanced Querying:** Full implementation of dynamic **Global Search**, **Multi-column Sorting**, and **Efficient Pagination**.
- **🚦 CORS Optimized:** Pre-configured for seamless communication with **Angular** frontend.
- **⚡ .NET 10 Powered:** Utilizing the latest C# features and performance optimizations.

---

## 🛠️ Tech Stack

<div align="center">
  <img src="https://skillicons.dev/icons?i=dotnet,cs,postgres,docker,postman" />
</div>

- **Runtime:** .NET 10 (ASP.NET Core API)
- **Database:** PostgreSQL with EF Core
- **Documentation:** Swagger / OpenAPI
- **Patterns:** Generic Repository, Unit of Work, Dependency Injection

---

## 📂 Project Structure Visualizer

```text
📁 Employee.api (Root)
 ├── 📄 Solution 'Employee.api'
 ├── 📁 Employee.Domain          <-- Pure Entities (No dependencies)
 ├── 📁 Employee.Application     <-- Logic Interfaces & Contracts
 ├── 📁 Employee.Infrastructure  <-- Persistence & Repositories
 └── 📁 Employee.api             <-- Controllers & Startup Config
