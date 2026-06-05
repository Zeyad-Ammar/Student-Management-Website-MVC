# Student Management System

A web-based Student Management System developed using ASP.NET Core MVC and Entity Framework Core. The application allows administrators to manage students and departments through a secure authentication system and a user-friendly interface.

## Features

### Authentication & Authorization

* Admin Registration
* Admin Login & Logout
* Session-based access control
* Protected routes for authorized users only

### Student Management

* Add new students
* View all students
* Edit student information
* Delete students
* View detailed student profiles
* Assign students to departments
* Email uniqueness validation

### Department Management

* Add new departments
* View all departments
* Edit department information
* Delete departments
* View department details
* Display all students belonging to a department
* Department name uniqueness validation

### Admin Profile Management

* View admin details
* Update admin information

---

## Technologies Used

* ASP.NET Core MVC
* C#
* Entity Framework Core
* SQL Server
* Razor Views
* Bootstrap
* HTML5
* CSS3

---

## Project Structure

```text
Controllers/
│
├── AdminController.cs
├── StudentController.cs
├── DepartmentController.cs
└── HomeController.cs

Models/
│
├── clsAdmin.cs
├── clsStudent.cs
├── clsDepartment.cs
└── Database Context

Views/
│
├── Admin
├── Student
├── Department
└── Home
```

---

## Database Design

### Admin

| Field    |
| -------- |
| Id       |
| Name     |
| Email    |
| Password |

### Student

| Field        |
| ------------ |
| Id           |
| Name         |
| Age          |
| Address      |
| Phone        |
| Email        |
| Password     |
| DepartmentId |

### Department

| Field |
| ----- |
| Id    |
| Name  |

### Relationships

* One Department can contain many Students.
* Each Student belongs to one Department.

---

## Application Workflow

1. Admin registers an account.
2. Admin logs into the system.
3. Admin can:

   * Manage students.
   * Manage departments.
   * Update profile information.
4. All management operations are restricted to authenticated administrators.

---

## Validation Rules

### Student

* Required fields validation
* Unique email validation

### Department

* Unique department name validation

### Admin

* Unique email validation
* Login credential verification

---

## Getting Started

### Installation

1. Clone the repository:

2. Open the solution in Visual Studio.

3. Update the database connection string.

4. Apply migrations:

```bash
Update-Database
```

5. Run the application.


---

## Learning Objectives

This project was built to practice:

* ASP.NET Core MVC architecture
* Entity Framework Core
* CRUD operations
* Model Validation
* Authentication and Authorization concepts
* Database relationships
* Razor Views and MVC Pattern

