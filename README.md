# Expense management system - ASP.NET 8.0 MVC

Academic project developed for the course Programming 2 (ORT).

## Technologies
- ASP.NET 8.0 MVC
- C#
- HTML / CSS (views)

## Description
Web application for managing employee expenses with authentication and role-based authorization.
Users must log in using email and password. Depending on their role, different options are available.

## Roles
- Empleado: can register and view their expenses
- Gerente: can revoew and manage employees` expenses

## Main Features
- Login with email and password
- Role-based authorization (Employee / Manager)
- Restricted access to viewsa and actions
- Users without authentication or permissions cannot access restricted pages, even via URL
- MVC architecture

## Concepts applied
This project reinforces object-oriented programming principles, including:
- Encapsulation
- Inheritance
- Polymorohism
- Use of base and derived classes
- Responsibility seoaration within the MVC architecture

## Project structure
- Dominio: business logic and domain models
- WebApplication: MVC web application
- Consola: console utilities
- UML: diagrams
