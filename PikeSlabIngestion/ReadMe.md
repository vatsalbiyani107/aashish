# Steel Plant Level 2 Ingestion Service

A .NET 8 Web API for ingesting steel slab production data, storing it in Microsoft SQL Server, and tracking slab status changes with an audit trail.

---

# Tech Stack

- **Framework:** .NET 8 Web API
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **API Documentation:** Swagger/OpenAPI

Database connection settings are configured in **`appsettings.json`**.

---

# Getting Started

## Prerequisites

Before running the project, ensure you have:

- .NET 8 SDK
- Microsoft SQL Server
- Entity Framework Core CLI

---

# Running the Application

Navigate to the folder containing `PikeSlabApi.csproj`.

## 1. Restore Packages

```bash
dotnet restore
```

## 2. Build the Project

```bash
dotnet build
```

## 3. Create the Initial Migration

```bash
dotnet ef migrations add InitialSetup
```

## 4. Update the Database

```bash
dotnet ef database update
```

## 5. Run the API

```bash
dotnet run
```

---

# Swagger UI

Once the application starts, open Swagger in your browser:

```
https://localhost:7021/swagger
```

> **Note:** If your application uses a different port, check the terminal output after running `dotnet run`.

---

# Resetting the Database

If you want to completely reset the project and rebuild the database from scratch:

## 1. Drop the Database

```bash
dotnet ef database drop --force
```

## 2. Delete Existing Migrations

Windows:

```bash
rmdir /s /q Migrations
```

Linux/macOS:

```bash
rm -rf Migrations
```

## 3. Clean Build Artifacts

Windows:

```bash
dotnet clean
rmdir /s /q obj
rmdir /s /q bin
```

Linux/macOS:

```bash
dotnet clean
rm -rf obj bin
```

## 4. Rebuild Everything

```bash
dotnet build
dotnet ef migrations add InitialSetup
dotnet ef database update
dotnet run
```

---

# Initial Setup

Before testing the API:

1. Configure the database connection in `appsettings.json`.
2. Run the database migration.
3. Execute the required stored procedure(s) in SQL Server which is inside `./PikeSlabApi/SP`.
4. Start the API.
5. Test endpoints using Swagger.

---

# Sample API Requests

**Endpoint**

```
POST /api/slabs/ingest
```

### Sample Payload 1

```json
{
  "slabId": "HSM-2024-00140",
  "weight": 20050,
  "length": 11050,
  "width": 1200,
  "status": "InProduction"
}
```

### Sample Payload 2

```json
{
  "slabId": "HSM-2024-00142",
  "weight": 20030,
  "length": 11003,
  "width": 1200,
  "status": "InProduction"
}
```

### Sample Payload 3

```json
{
  "slabId": "HSM-2024-00143",
  "weight": 20035,
  "length": 11005,
  "width": 1200,
  "status": "InProduction"
}
```

---

# Database Verification

The following SQL queries can be used to verify ingestion, test date filtering, and inspect status history.

```sql
-- View current data
SELECT * FROM Slabs; 
SELECT * FROM SlabStatusLogs; 

-- Move one slab back by one day
UPDATE Slabs SET Status = 1, 
    UpdatedAt = DATEADD(DAY, -1, UpdatedAt) 
WHERE SlabId = 'HSM-2024-00140'; 

-- Return slab to InProduction
UPDATE Slabs SET Status = 0 
WHERE SlabId = 'HSM-2024-00142'; 

-- Move another slab forward by one day
UPDATE Slabs SET Status = 2, 
    UpdatedAt = DATEADD(DAY, 1, UpdatedAt) 
WHERE SlabId = 'HSM-2024-00143'; 

-- Verify results
SELECT * FROM Slabs; 
SELECT * FROM SlabStatusLogs; 
```

---

# Concurrency Handling for PART-2

The application uses **optimistic concurrency** through SQL Server's `RowVersion` (`[Timestamp] byte[]`).

### How it works

- Each row contains a SQL Server concurrency token.
- EF Core automatically checks this token during updates.
- If another request modifies the same record before the current transaction completes:
  - EF Core throws a `DbUpdateConcurrencyException`.
  - The API catches the exception.
  - The request is rejected with **HTTP 409 Conflict**.
- This prevents stale updates from overwriting newer data.

---

# Performance Improvements of PART-3

## Previous Implementation

The original reporting endpoint suffered from an **N+1 query problem**:

- Loaded all records into memory using `.ToList()`.
- Executed an additional database query for every slab.
- Generated excessive database round trips.
- Increased memory usage and response times.

## Optimized Implementation

The endpoint was rewritten using **LINQ projections (`.Select()`)**.

### Improvements

- Filtering is executed directly in SQL Server.
- Aggregation and projection occur in the database.
- Only the required fields are retrieved.
- Reporting completes in **a single database query**.
- Significantly lower memory usage and reduced network overhead.

---

# Project Features

- Slab ingestion API
- SQL Server persistence
- Status history logging
- Swagger documentation
- Optimistic concurrency control
- Entity Framework Core migrations
- Efficient reporting queries
- Audit trail for slab status changes

---

# Typical Development Workflow

```text
Restore Packages
        ?
Build Project
        ?
Create Migration
        ?
Update Database
        ?
Run Stored Procedure
        ?
Run API
        ?
Open Swagger
        ?
POST Sample Payloads
        ?
Verify Database
```