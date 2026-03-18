📦 Stockify - Advanced Stock & Supplier Management System
Stockify is a professional, high-performance desktop application built with a strict N-Tier Architecture to manage products, categories, and suppliers with a focus on data integrity and security.

Unlike basic CRUD applications, Stockify implements manual ADO.NET data mapping and custom business logic layers to demonstrate deep understanding of software engineering principles.

🛠 Engineering Highlights
-Professional N-Tier Architecture: Separation of concerns across 5 distinct layers: UI, BusinessLogicLayer, DataAccessLayer, Entities, and Core.

-Secure Authentication: User passwords are never stored in plain text. Implementing SHA-256 hashing ensures that even in a database breach, user credentials remain encrypted.

-Modern Identifier Strategy: Switched from predictable int IDs to UniqueIdentifiers (GUIDs) to ensure global uniqueness and prevent ID enumeration attacks.

-Relational Integrity: Complex SQL logic using Inner Joins to fetch multi-table data (Products with Category and Supplier names) directly via optimized ADO.NET queries.

-Custom Exception Handling: Implementation of a specialized exception hierarchy (ValidationException, DuplicateRecordException, etc.) for precise error reporting and improved UX.

🚀 Technical Stack
-Language: C# (.NET)

-Database: Microsoft SQL Server

-Data Access: ADO.NET (Manual Mapping & Parameterized Queries)

-Security: System.Security.Cryptography (SHA-256)

-Architecture: Layered Architecture (Entities -> DAL -> BLL -> UI)

📁 Project Structure
Layer / Responsibility
-Stockify.UI / Modern WinForms dashboard with a dynamic child-form management system.
-Stockify.BLL / "Business rules, data validation, and password hashing logic."
-Stockify.DAL / Optimized ADO.NET repositories with a generic BaseRepository for DRY code.
-Stockify.Entities / Domain models representing the relational database schema.
-Stockify.Core / Cross-cutting concerns including security helpers and custom exceptions.

⚙️ Setup & Configuration
-Database: Execute the provided SQL scripts in your local SQL Server instance to create the StockifyDB schema.

-Connection Settings: Run the SQL file in the repository and update the connection string according to your SQL server.

-Build: Open the .sln file in Visual Studio and build the solution to restore all project references.