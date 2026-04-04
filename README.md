# BookStore API

Backend assignment for **Insurtix** (Code Oasis).

A pragmatic .NET 8 Web API for managing books stored in an XML file, supporting full CRUD operations and an HTML reporting endpoint.

---

## ✨ Overview

This solution focuses on:
- simplicity and clarity
- clean separation of concerns
- maintainable structure

The system allows:
- managing books (create, read, update, delete)
- storing data in XML (as required)
- generating an HTML report of books

---

## 🏗 Architecture

Single Web API project with layered structure:

```text
Controllers → Services → Repository → XML file
```
### Layers

- **Controllers**
  - Thin
  - Handle HTTP concerns only

- **Services**
  - Business logic
  - Validation
  - Mapping between DTOs and domain models

- **Repository**
  - XML read/write using `XDocument`
  - Isolated from business logic

- **Models**
  - Domain (`Book`)
  - DTOs (`CreateBookRequest`, `UpdateBookRequest`, `BookResponse`)
  - Configuration (`XmlStorageOptions`)
  - Common (`ErrorResponse`)

---

## ⚙️ Run Instructions

### Prerequisites
- .NET 8 SDK

### Run the application

```bash
dotnet run
```

Swagger will open automatically at:
```
https://localhost:7098/swagger
```
---

## ⚙️ XML Configuration

The XML file path is configurable via:

```json
"XmlStorage": {
  "FilePath": "Data/books.xml"
}
```

- Supports relative or absolute paths
- If file is missing or empty → it is initialized with `<bookstore />`

---

## 📡 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/books` | Get all books |
| GET | `/api/books/{isbn}` | Get book by ISBN |
| POST | `/api/books` | Create book |
| PUT | `/api/books/{isbn}` | Update book |
| DELETE | `/api/books/{isbn}` | Delete book |
| GET | `/api/reports/books/html` | HTML report |

---

## 📄 HTML Report

Returns a simple HTML table containing:
- title
- authors (comma-separated)
- category
- year
- price

Books are sorted alphabetically by title.

---

## ⚠️ Assumptions

- ISBN is a **unique identifier** (13-digit numeric)
- XML is the **single source of truth**
- No database is used (per assignment)
- Multiple authors are supported
- Language defaults to `"en"` if not provided
- File path may differ between environments
- Basic validation uses data annotations + service-level validation

---

## 🧠 Technical Decisions

- **Layered architecture (Controller → Service → Repository)**  
  Keeps responsibilities clear and code maintainable without over-engineering.

- **XML handled only in repository**  
  Prevents leaking data access logic into business layers.

- **Fail-fast validation approach**  
  Simpler and predictable. First validation error is returned.

- **Global exception middleware**  
  Centralized error handling with consistent API responses.

- **SemaphoreSlim for write operations**  
  Prevents concurrent file corruption in a multi-request scenario.

- **Re-validation inside repository**  
  Guards against race conditions (e.g., duplicate ISBN on concurrent requests).

- **Full object replacement on update**  
  Simpler and safer than partial mutation.

- **Minimal dependencies**  
  Keeps the solution lightweight.

---

## 🚀 Future Improvements

If extended beyond the assignment:

- Replace XML with a database (e.g., SQL Server)
- Add unit and integration tests
- Introduce structured logging
- Improve validation to return aggregated errors
- Add pagination/filtering for books
- Support partial updates (PATCH)
- Introduce caching for read operations
- Improve report styling or export options (PDF, CSV)
- authentication/authorization
  
---

## 🧩 Notes

This solution intentionally balances:
- practical implementation speed
- clean structure
- room for future growth

It avoids unnecessary complexity while still demonstrating architectural thinking suitable for scaling.
