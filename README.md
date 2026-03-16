# Customer Support Ticket System

## Overview

The **Customer Support Ticket System** is a desktop-based ticket management application built using **C# WinForms** for the frontend and **ASP.NET Core Web API (.NET 9)** for the backend, with **MySQL** as the database.

The system allows users to create support tickets and administrators to manage them efficiently.

---

# Features

## User Features
- Login to the system
- Create support tickets
- View their own tickets
- Add comments to tickets

## Admin Features
- View all tickets
- Assign tickets to users
- Update ticket status
- View ticket comments
- View ticket status history

---

# Business Rules Implemented

### 1. Ticket Number Auto Generation
Each ticket automatically receives a unique ticket number.

Example:
```
TCK-20260314191911
```

---

### 2. Ticket Status Flow

Ticket status follows this strict order:

```
Open → InProgress → Closed
```

Invalid transitions are not allowed.

---

### 3. Closed Tickets Protection

Closed tickets **cannot be modified**.

If attempted, the system returns an error.

---

### 4. Admin Actions Logging

All ticket status updates are logged in:

```
TicketStatusHistory
```

This ensures traceability.

---

### 5. Server Time for Dates

All timestamps such as:

- CreatedDate
- UpdatedDate

are generated using **server time**.

---

# Technology Stack

| Layer | Technology |
|------|-----------|
Frontend | C# WinForms (.NET) |
Backend | ASP.NET Core Web API (.NET 9) |
ORM | Entity Framework Core |
Database | MySQL |
API Communication | HttpClient |

---

# Project Structure

```
customer-support-ticket-system
│
├── SupportTicket.API
│   ├── Controllers
│   ├── Repositories
│   ├── DTOs
│   ├── Models
│   └── Data
│
├── SupportTicket.Desktop
│   ├── Forms
│   ├── Services
│   └── Models
│
├── database
│   └── support_ticket_db.sql
│
├── README.md
└── CustomerSupportTicketSystem.sln
```

---

# Database Setup

Run the SQL script located at:

```
database/support_ticket_db.sql
```

This script will create the following tables:

- Users
- Tickets
- TicketComments
- TicketStatusHistory

---

# Default Users

### Admin

```
Username: admin
Password: admin123
```

### User

```
Username: user
Password: user123
```

---

# How to Run the Application

### Step 1 — Setup Database

Run the SQL script using **MySQL Workbench** or any MySQL client.

```
database/support_ticket_db.sql
```

---

### Step 2 — Configure Connection String

Update the connection string inside:

```
SupportTicket.API/appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;database=SupportTicketDB;user=root;password=yourpassword"
}
```

---

### Step 3 — Run Backend API

Run the following project:

```
SupportTicket.API
```

This will start the ASP.NET Core Web API.

---

### Step 4 — Run Desktop Application

Run the project:

```
SupportTicket.Desktop
```

---

### Step 5 — Login

Use one of the default accounts:

```
Admin → admin / admin123
User → user / user123
```

---

# API Endpoints

| Method | Endpoint | Description |
|------|------|------|
POST | /api/auth/login | User login |
GET | /api/Ticket | Retrieve tickets |
POST | /api/Ticket | Create ticket |
PUT | /api/Ticket/status | Update ticket status |
POST | /api/Ticket/comment | Add comment |

---

# Error Handling

The system implements:

- API error responses using HTTP status codes
- Try-catch blocks in API
- Exception handling in Desktop App
- User-friendly messages in UI

---

# Validation

Validation is implemented at both levels:

### Frontend Validation
- Required field validation
- Input validation

### Backend Validation
- DTO validation
- Business rule validation
- Status transition validation

---

# Author

Hitesh Kasina