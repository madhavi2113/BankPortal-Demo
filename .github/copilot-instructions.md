# Copilot Instructions for BankPortal (.NET 8 Banking Web App Demo)

## Project Overview

- **App Name:** BankPortal
- **Technology Stack:** ASP.NET Core Razor Pages, Entity Framework Core (EF Core), SQLite
- **Audience:** Enterprise banking (Bank of Montreal) – demo data only, no real customer data

---

## Coding Standards

- **Indentation:** Use 4 spaces for all code indentation.
- **Naming Conventions:** Follow standard C# naming conventions (PascalCase for types/methods, camelCase for variables/fields).
- **Method Design:** Keep methods small and focused; avoid large or complex methods.
- **Naming:** Use clear, descriptive names for all classes, methods, variables, and files.

---

## Architecture Guidelines

- **UI:** Use Razor Pages for all UI components.
- **Dependency Injection:** All services and repositories must be registered and resolved via dependency injection.
- **Repository Pattern:** Data access must use the repository pattern.
- **Service Layer:** Business logic should reside in a dedicated services layer, not in Razor Pages or repositories.

---

## Validation

- **Data Annotations:** Use data annotations for model validation.
- **Server-Side Validation:** All user input must be validated on the server side, even if client-side validation is present.

---

## Security

- **PII Logging:** Do not log personally identifiable information (PII) under any circumstances.
- **Demo Data:** Never use real bank or customer data; only use demo or mock data.
- **Input Sanitization:** Sanitize all user inputs to prevent injection attacks.
- **Secrets Management:** Do not store secrets, passwords, or sensitive keys in source code or configuration files.

---

## Business Rules

- **Negative Balances:** Prevent accounts from having negative balances.
- **Debit Operations:** Do not allow debits that exceed the current account balance.
- **Transaction Amounts:** All transaction amounts must be positive numbers.

---

## Testing

- **Unit Tests:** Use xUnit for all unit tests.
- **Edge Cases:** Ensure tests cover edge cases and business rule violations.
- **Code Coverage:** Aim for at least 80% code coverage across the solution.

---

## General

- **Documentation:** Comment code where necessary to explain complex logic or business rules.
- **Demo Only:** This project is for demonstration purposes only and must not be used in production or with real customer data.

---
