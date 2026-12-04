
# SafeVault – Secure User Management Application

## Project Overview
SafeVault is a secure user management application built using ASP.NET Core, C#, Entity Framework Core, and SQL Server. It demonstrates important web application security practices, including input validation, password hashing, authentication, authorization, and protection against common security vulnerabilities.

## Features
- Secure user registration and login
- Input validation using Data Annotations
- SQL Injection risk reduction using Entity Framework Core LINQ queries
- Secure password hashing using ASP.NET Core PasswordHasher
- Cookie-based authentication
- Role-Based Access Control (RBAC)
- Admin-only protected endpoints
- CSRF protection using antiforgery tokens
- Login rate limiting
- Security response headers
- Centralized error handling
- Unit tests for password security, input validation, and authorization configuration

## Technologies Used
- C#
- ASP.NET Core
- Entity Framework Core
- SQL Server
- xUnit
- GitHub Copilot

## Security Measures
1. User input is validated before processing.
2. Passwords are stored as secure hashes rather than plain text.
3. EF Core LINQ queries are used to reduce SQL Injection risks.
4. Authentication cookies use HttpOnly, Secure, and SameSite settings.
5. Authorization attributes restrict administrator endpoints.
6. Antiforgery tokens help protect against CSRF attacks.
7. Login rate limiting helps reduce repeated login attempts.
8. Security headers provide additional browser-side protection.

## Testing
The project includes tests for:
- Password hashing and verification
- Invalid password rejection
- SQL injection-like username validation
- HTML script-like username validation
- Valid registration input
- Admin authorization configuration

**Note:** Tests have been written but must be executed with `dotnet test` before reporting their results. Database-backed SQL Injection tests and browser-based XSS integration tests are not yet included.

## GitHub Copilot Contribution
GitHub Copilot was used to assist with code generation, input validation, authentication, authorization, security testing, debugging ideas, and code improvements. Its suggestions were reviewed and incorporated during development.

## Project Repository
[SafeVault – GitHub Repository](https://github.com/basumishra8102-dev/SafeVault)

## Conclusion
SafeVault demonstrates the implementation of essential security practices in a web application. It provides a foundation for learning secure authentication, authorization, input validation, and application security.
