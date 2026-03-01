# Fixed Income Risk Analytics Platform

A comprehensive platform for analyzing and managing fixed income securities risk. This system provides advanced pricing models, risk metrics calculation, and real-time analytics for bond portfolios, enabling financial institutions to make informed investment decisions and maintain regulatory compliance.

## Projects

### FixedIncome.Core
Core business logic library containing pricing models, risk calculation engines, and domain entities for fixed income securities. This library is framework-agnostic and can be used across different application types.

### FixedIncome.Core.Tests
Comprehensive test suite for the Core library using xUnit and FluentAssertions. Ensures reliability and correctness of pricing algorithms and risk calculations through unit and integration tests.

### FixedIncome.Api
RESTful API built with ASP.NET Core 8 that exposes the platform's functionality. Features secure configuration management through Azure Key Vault integration, health monitoring endpoints, and comprehensive API documentation via Swagger/OpenAPI.
