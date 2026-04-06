# WoDocs — Documentation Portal

منصة توثيق داخلية للشركة مبنية بـ ASP.NET Core MVC، تدعم اللغتين العربية والإنجليزية.

A bilingual (Arabic/English) internal documentation portal built with ASP.NET Core MVC.

---

## Features / المزايا

- **Bilingual UI** — Full Arabic (RTL) and English support, switchable via language toggle
- **Product-based Documentation** — Organize docs by product and version
- **Markdown Editor** — Monaco Editor with live preview for writing documentation
- **Syntax Highlighting** — Prism.js for code blocks (C#, JSON, SQL, PowerShell, Bash, etc.)
- **Search** — Full-text search with autocomplete
- **Admin Panel** — Manage products, versions, and pages
- **Dark/Light Theme** — Toggle between themes with persistent preference
- **Responsive Design** — Bootstrap 5 with mobile sidebar support
- **Role-based Access** — Admin and Reader roles via ASP.NET Identity

## Tech Stack / التقنيات

| Component       | Technology                          |
|-----------------|-------------------------------------|
| Framework       | ASP.NET Core MVC (.NET 10)          |
| Database        | SQL Server + Entity Framework Core  |
| Authentication  | ASP.NET Core Identity               |
| Markdown        | Markdig                             |
| CSS Framework   | Bootstrap 5.3.3 (+ RTL)            |
| Icons           | Bootstrap Icons 1.11.3              |
| Code Editor     | Monaco Editor 0.52.2                |
| Syntax Highlight| Prism.js 1.29.0                     |

## Project Structure / هيكل المشروع

```
DocsPortal.slnx
src/
├── DocsPortal.Core/        # Models & Interfaces
├── DocsPortal.Data/        # EF Core DbContext & Seed Data
├── DocsPortal.Services/    # Markdown rendering service
└── DocsPortal.Web/         # MVC Web Application
    ├── Controllers/
    ├── Views/
    ├── ViewModels/
    └── wwwroot/             # Static files (CSS, JS, images)
```

## Prerequisites / المتطلبات

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or remote)

## Setup / التشغيل

1. **Clone the repository:**
   ```bash
   git clone <repo-url>
   cd docs_1
   ```

2. **Update the connection string** in `src/DocsPortal.Web/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=DocsPortal;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
     }
   }
   ```

3. **Build and run:**
   ```bash
   dotnet build src/DocsPortal.Web/DocsPortal.Web.csproj
   dotnet run --project src/DocsPortal.Web/DocsPortal.Web.csproj
   ```

4. **Open in browser:**
   ```
   http://localhost:5014
   ```

## Default Admin Account / حساب المسؤول

| Field    | Value              |
|----------|--------------------|
| Username | `admin`            |
| Email    | `admin@wotn.com.sa`|
| Password | `Wotn@@2030`       |

> Access the admin panel at `/admin` after logging in at `/Account/Login`.

## Language / اللغة

Switch between Arabic and English using the language toggle (🌐) in the navigation bar. The selection is saved in a cookie.

---

&copy; WoDocs — All rights reserved.
