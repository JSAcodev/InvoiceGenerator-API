# 🗂️ Documentation - Invoice API System

## 📋 Table of Contents

- [Overview](#overview)
- [Tech Stack & Dependencies](#tech-stack--dependencies)
- [Project Architecture](#project-architecture)
- [Layer Structure](#layer-structure)
- [Domain Layer](#domain-layer)
- [Data Layer](#data-layer)
- [Business Layer](#business-layer)
- [API Layer](#api-layer)
- [Logging Setup](#logging-setup)

---

## Overview

This REST API gives you a flexible way to generate invoices with automatic numbering. It's designed so any developer can jump in and start using it right away. You can create multiple invoice templates tailored to different business needs, regions, or accounting standards—whatever works for you.

Built on .NET 10, it uses a layered architecture that keeps things organized and easy to maintain. The best part? It's completely **open source and modifiable**. Feel free to adapt the code however you need without any restrictions.

### Key Features

- ✅ **Automatic invoice number generation with customizable patterns**
- ✅ **Multiple templates for different invoice types or regions**
- ✅ **Reset system to restart number sequences**
- ✅ **Clean layered architecture that's easy to understand and modify**
- ✅ **Open source code ready to customize to your needs**
- ✅ **JSON persistence** for local development (easily swappable with SQL Server, PostgreSQL, MongoDB, or any other database by following the repository interface contract)

---

## Tech Stack & Dependencies

### Core Framework
- **.NET 10** - Main framework
- **ASP.NET Core** - For the REST API

### NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| **Mapster** | `7.4.0` | Object mapping (DTO ↔ Entities) |
| **Mapster.DependencyInjection** | `1.0.1` | Mapster integration with ASP.NET Core DI |
| **Serilog.AspNetCore** | `10.0.0` | Structured logging |
| **Serilog.Sinks.Console** | `6.1.1` | Console log output |
| **Scalar.AspNetCore** | `2.11.9` | Interactive API documentation |
| **Microsoft.Extensions.Logging** | `10.0.1` | .NET logging abstractions |

---

## Project Architecture

### Layer Diagram

```
┌─────────────────────────────────────┐
│         API Layer                   │  ← Controllers, Middleware
│  (Presentation & HTTP Entry)        │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│       Business Layer                │  ← Services, Mappings, DTOs
│    (Rules & Processes)              │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│        Domain Layer                 │  ← Entities
│   (Domain Models)                   │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│         Data Layer                  │  ← Repository, Interface
│   (Data Access)                     │
└─────────────────────────────────────┘
```

### Design Principles

* **Separation of Concerns:** Each layer has its own specific purpose and stays focused on it.
* **Open/Closed Principle:** The code is open for extension but closed for modification (you can add new templates without touching the core logic).
* **Single Responsibility Principle:** Each class has one reason to change.

---

## Layer Structure

### Directory Structure

```
InvoiceGenerator/                           # Solution (4 projects)
│
├── Business/                               # Business Logic Layer
│   ├── DTOs/
│   ├── Mappings/
│   └── Services/
│
├── Data/                                   # Data Layer
│   ├── Interfaces/
│   └── Repositories/
│
├── Domain/                                 # Domain Layer
│   └── Entities/
│
└── InvoiceGenerator/                       # API Layer (Presentation)
    ├── Controllers/
    ├── Middleware/
    ├── Storage/
    ├── appsettings.json
    └── Program.cs
```

---

## Domain Layer

### Purpose
The domain layer only contains the core business entities. It represents the heart of the invoice system and doesn't depend on any external frameworks or technologies.

### Main Entities

#### Template

Represents a customizable invoice template with its pattern and current numbering.

#### Invoice

Represents a generated invoice from a specific template, including all the numbering info and generation date.

##### Example of generated data structure:
```json
{
  "name": "Test",
  "invoiceNumber": "inv-22-000000000000002",
  "nextInvoice": "inv-22-000000000000003",
  "date": "2025-12-22T17:06:45.908192-06:00",
  "pattern": "INV-{dd}-{number:15}",
  "currentValue": 2
}
```

---

## Data Layer

### Purpose
Handles data persistence using JSON files. It implements the repository interfaces and provides a simple, portable storage mechanism without needing external databases.

### Structure

#### Interfaces/
Contains the repository interfaces that define the contracts for data operations.

- **IRepository.cs**: Generic or specific interface for CRUD operations

#### Repositories/
Concrete repository implementations.

- **JsonRepository.cs**: Handles all read/write operations to the JSON file with concurrency control

---

## Business Layer

### Purpose
Contains all the application's business logic, DTOs for data transfer, and mapping configuration between entities and DTOs. It's responsible for processing patterns, generating invoice numbers, and validating domain rules.

### Structure

#### DTOs/Request/
Contains the data transfer objects for incoming requests.

#### DTOs/Response/
Contains the data transfer objects for responses.

#### Mappings/
Mapster configuration for automatic mapping between entities and DTOs.

#### Services/
Business logic implementation.

- **InvoiceService.cs**: Main service that handles:
  - Template creation
  - Invoice generation with sequential numbering
  - Pattern processing with tokens like `{year}`, `{month}`, `{day}`, `{number:x}`
  - Template resets
  - Template and invoice queries

### Invoice Generation Logic

The service processes customizable patterns by replacing tokens:
- **`{year}` or `{yyyy}`**: Current year (4 digits)
- **`{month}` or `{mm}`**: Current month (2 digits)
- **`{day}` or `{dd}`**: Current day (2 digits)
- **`{number:x}`**: Sequential number with x digits (with leading zeros)

Every time an invoice gets generated, the `currentValue` automatically increments.

---

## API Layer

### Purpose

Exposes HTTP endpoints and handles client requests. It transforms responses into proper JSON format, manages HTTP status codes, and provides centralized error handling through middleware.

### Structure

#### Controllers/InvoiceController.cs
Single controller that exposes all REST API endpoints for template and invoice management.

**Available endpoints:**
- `POST /invoice/newtemplate` - Create new template
- `GET /invoice/templates` - Get all templates
- `GET /invoice/template` - Get template by ID
- `POST /invoice/nextinvoice` - Generate next invoice
- `GET /invoice/invoices` - Get all invoices
- `GET /invoice/invoice/{name}` - Get last invoice by template name
- `POST /invoice/resettemplate` - Reset template counter

#### Middleware/ErrorHandlingMiddleware.cs
Global middleware that catches all exceptions and transforms them into appropriate HTTP responses.

#### Storage/
Directory containing the JSON files for data persistence.

**Files:**
- **Invoices.json**: Stores all generated invoices
```json
{
  "name": "Test",
  "invoiceNumber": "invc-22-000000000000002",
  "nextInvoice": "invc-22-000000000000003",
  "date": "2025-12-22T17:06:45.908192-06:00",
  "pattern": "INVC-{dd}-{number:15}",
  "currentValue": 2
}
```

- **Templates_Invoices.json**: Stores created templates
```json
{
  "id": "11571eff-5e2c-4a62-ba9a-0983844d0846",
  "name": "Test",
  "pattern": "INVC-{dd}-{number:15}",
  "description": null
}
```

---

## Logging Setup

The project uses Serilog for structured logging with console output, making it easy to monitor and debug the application in real-time.