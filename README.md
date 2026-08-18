# 🔐 SecureVault — Role-Based Access Control System

A multi-role document management system built with ASP.NET Core MVC,
demonstrating enterprise-level Authentication & Authorization concepts.

## 🎯 Project Overview

SecureVault simulates a **company internal portal** where each user
can only access what their role permits — just like real enterprise systems.

## 👥 User Roles

| Role | Access Level |
|------|-------------|
| 👑 Admin | Full access — users manage, roles assign, all documents |
| 👔 Manager | Team documents — approve/reject employee submissions |
| 👨‍💼 Employee | Own documents only — upload & view |
| 🌐 Guest | Public documents only — no login required |

## 🏗️ Auth Concepts Covered

| Feature | Implementation |
|---------|---------------|
| Register / Login / Logout | ASP.NET Core Identity |
| Password Hashing | Identity built-in (automatic) |
| Remember Me | Persistent Cookie Authentication |
| Role-Based Access | `[Authorize(Roles="Admin")]` |
| Policy-Based Access | Custom Requirements & Handlers |
| Department Policy | `DepartmentRequirement` + `DepartmentHandler` |
| Account Age Policy | `MinimumAccountAgeRequirement` |
| Custom 403 Page | `UseStatusCodePagesWithReExecute` |
| Custom 404 Page | `StatusCode` action in HomeController |

## 🗂️ Project Structure
SecureVault/
├── Authorization/
│ ├── Requirements/
│ │ ├── DepartmentRequirement.cs
│ │ └── MinimumAccountAgeRequirement.cs
│ └── Handlers/
│ ├── DepartmentHandler.cs
│ └── MinimumAccountAgeHandler.cs
├── Controllers/
│ ├── AccountController.cs ← Register/Login/Logout
│ ├── AdminController.cs ← User Management
│ ├── DocumentController.cs ← Employee Area
│ ├── HomeController.cs ← Public Pages
│ └── ManagerController.cs ← Approve/Reject
├── Data/
│ └── AppDbContext.cs ← Identity DbContext
├── Models/
│ ├── AppUser.cs ← Extended IdentityUser
│ ├── Document.cs
│ └── ViewModels/
├── Services/
│ └── DocumentStore.cs ← In-Memory Storage
└── Views/
├── Account/ ← Login/Register/AccessDenied
├── Admin/ ← User Management
├── Document/ ← Employee Views
├── Home/ ← Public Pages + Error Pages
└── Manager/ ← Approval Views


## 🚀 Getting Started

```bash
git clone https://github.com/ranamudassirali/SecureVault
cd SecureVault
dotnet run
```

### Default Admin Account

Email: admin@securevault.com
Password: Admin123!


## 🧪 Test Scenarios

| Test | User | URL | Expected |
|------|------|-----|----------|
| 1 | Any (logged out) | `/Admin` | 🔑 Login redirect |
| 2 | Employee | `/Admin` | 🚫 Access Denied |
| 3 | IT Dept user | `/Document/Confidential` | ✅ Access |
| 4 | HR Dept user | `/Document/Confidential` | 🚫 Access Denied |
| 5 | Manager | `/Manager` | ✅ Approve/Reject |
| 6 | Any | `/xyz` | 🔍 Custom 404 |

## 💡 Key Learnings

- **Cookie Authentication** — browser automatically manages session
- **Role vs Policy** — roles are simple, policies are powerful
- **Custom Requirements** — any business rule can become a policy
- **Identity built-ins** — password hashing, lockout, token providers

## 🛠️ Tech Stack

- ASP.NET Core 10 MVC
- ASP.NET Core Identity
- Entity Framework Core (In-Memory)
- Bootstrap 5
- C# 13

## 📚 Learning Roadmap

- ✅ Stage 1 — Razor Pages (LearningTracker)
- ✅ Stage 2 — MVC (DevBoard)
- ✅ Stage 3 — Web API (DevPulse API)
- ✅ Stage 4 — Auth & Authorization (SecureVault) ← You are here
- ⏳ Stage 5 — Advanced (Blazor, SignalR, gRPC)