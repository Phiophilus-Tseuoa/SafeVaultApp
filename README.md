# SafeVaultApp

# 🔐 SafeVault

**SafeVault** is a secure ASP.NET Core web application designed to store and manage sensitive information — including **user credentials** and **financial records** — with a strong focus on **data protection**, **role‑based access control**, and **defensive coding practices**.

---

## 📜 Features

- **Secure Authentication** – Verifies user credentials with hashed passwords using ASP.NET Core Identity hashing.
- **Role-Based Authorization** – Restricts sensitive routes (e.g., Admin Dashboard) to authorized roles only.
- **Input Sanitization** – Removes malicious characters, normalizes Unicode, and enforces strict allowlists.
- **Parameterized SQL Queries** – Prevents SQL injection by never concatenating untrusted data.
- **XSS Protection** – Encodes all user-provided content before rendering in HTML or JavaScript contexts.
- **Unit Tests for Security** – Automated tests simulate SQL injection and XSS attacks.
- **Modular Architecture** – Clean separation of Controllers, Services, Data Access, and Tests for maintainability.

---


---

## 🚀 Getting Started

### Prerequisites
- [.NET 6+ SDK](https://dotnet.microsoft.com/en-us/download)
- MySQL Server or SQL Server
- (Optional) Visual Studio or VS Code for development

### Installation
1. **Clone the repository**
   ```bash
   git clone https://github.com/Phiophilus-Tseuoa/SafeVault.git
   cd SafeVaultApp

2. Install Dependencies
   dotnet restore
   
4. Configure database
   Update appsettings.json with your connection string.
   Ensure the Users table exists, or run your schema migration script.
   
5. Run the application
   dotnet run
