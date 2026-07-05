# Smart Task Management System

## Overview

Smart Task Management System is a cloud-based web application built using **ASP.NET Core MVC (.NET 10)** that enables users to manage their daily tasks efficiently. The application provides secure user authentication, task management, file attachment support, and cloud storage integration using Microsoft Azure services.

This project demonstrates full-stack web development using ASP.NET Core and cloud deployment on Microsoft Azure.

---

🌐 Live Demo

https://smarttaskmanagement-ghh9akbfcxd6fpct.eastasia-01.azurewebsites.net/

## Features

- User Registration and Login
- Secure Authentication using ASP.NET Core Identity
- Create, View, Edit, and Delete Tasks
- Upload and View Task Attachments
- Store Task Data in Azure Cosmos DB
- Store File Attachments in Azure Blob Storage
- Store User Authentication Data in Azure SQL Database
- Responsive User Interface using Bootstrap
- Cloud Deployment using Azure App Service

---

## Technologies Used

### Backend
- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core
- ASP.NET Core Identity

### Frontend
- Razor Views
- HTML5
- Bootstrap

### Database
- Azure SQL Database
- Azure Cosmos DB

### Cloud Services
- Azure App Service
- Azure Blob Storage

### Development Tools
- Visual Studio 2026
- Git
- GitHub

---

## Azure Architecture

```
                    User
                      │
                      ▼
        ASP.NET Core MVC Application
                      │
      ┌───────────────┼────────────────┐
      │               │                │
      ▼               ▼                ▼
Azure SQL DB    Azure Cosmos DB   Azure Blob Storage
 (Identity)        (Tasks)         (Attachments)
```

---

## Project Structure

```
SmartTaskManagement
│
├── Controllers
├── Models
├── Views
├── Services
├── Data
├── Migrations
├── wwwroot
├── Program.cs
├── appsettings.json
└── SmartTaskManagement.csproj
```

---

## Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio 2026
- Azure SQL Database
- Azure Cosmos DB Account
- Azure Storage Account

### Installation

1. Clone the repository

```bash
git clone https://github.com/Narmatha-Parasuraman/SmartTaskManagement.git
```

2. Open the solution in Visual Studio.

3. Restore NuGet packages.

```bash
dotnet restore
```

4. Update the configuration values in `appsettings.json` or Azure App Service:

- SQL Connection String
- Azure Cosmos DB Endpoint
- Azure Cosmos DB Key
- Azure Blob Storage Connection String

5. Apply Entity Framework migrations.

```bash
dotnet ef database update
```

6. Run the application.

```bash
dotnet run
```

---

## Cloud Deployment

The application is deployed on **Microsoft Azure App Service** and integrates with:

- Azure SQL Database
- Azure Cosmos DB
- Azure Blob Storage

---

## Future Enhancements

- Task Priority Levels
- Due Date & Reminders
- Email Notifications
- Dashboard with Charts
- Search and Filter Tasks
- Role-Based Authorization
- REST API Integration
- Unit Testing
- Dark Mode

---

## Learning Outcomes

This project demonstrates practical experience with:

- ASP.NET Core MVC Development
- Entity Framework Core
- ASP.NET Core Identity
- Azure SQL Database
- Azure Cosmos DB
- Azure Blob Storage
- Azure App Service Deployment
- Git & GitHub Version Control
- Cloud-Based Application Development

---

## Author

**Narmatha Parasuraman**

GitHub: https://github.com/Narmatha-Parasuraman

---

## License

This project is intended for learning, portfolio, and demonstration purposes.
