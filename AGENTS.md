# Barangay Caingin E-Service System

## Before changing code

- Read all PDF handouts in `DATA/EDP LESSON` and `DATA/DATABASE LESSON` before modifying application code or SQL.
- Inspect the relevant source, callers, and database queries. For a curriculum review, give the user an assessment before editing the system. Identify what the handouts demonstrate, what can be simplified, and what needs to stay.
- Apply only the lessons relevant to the task. Keep code readable for a student explaining it during a project defense.

## C# and SQL style

- Prefer traditional C# syntax: explicit types and object creation, ordinary `using` blocks, simple classes, `List<T>`, loops, named event handlers where practical, and clear `try/catch` blocks. Avoid newer shorthand when it makes the code harder to explain.
- Follow the EDP ADO.NET examples. Use `SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlDataAdapter`, and `SqlTransaction` where appropriate. Prefer `Parameters.AddWithValue` for straightforward parameters. Keep an explicit SQL parameter type when it is needed for correctness or query performance and explain why.
- Prefer straightforward, parameterized SQL. Reuse the existing queries and schema when a simpler equivalent preserves behavior. Keep transactions, commit and rollback behavior, and the concurrency protections that prevent duplicate IDs and conflicting updates.

## Preserve the system

- Preserve existing features, database records, and the WinForms UI design. Do not delete tables, columns, records, or features without the user's permission. Do not change the schema merely to simplify the application code.
- Keep residents linked to their `Users` accounts, the first-admin setup, and the correct dashboard routing for both account roles.
- Keep salted PBKDF2, constant-time password verification, parameterized queries, safe legacy credential checks, and transaction safety. Never replace password hashing with plain-text storage or a fast general-purpose hash.
- Explain any essential technique that the handouts do not demonstrate, in plain language. For example, explain how a SQL Server lock hint protects a shared operation or how a built-in cryptography method protects passwords.
