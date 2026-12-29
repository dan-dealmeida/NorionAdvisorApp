# NorionAdvisorApp

[![.NET Build](https://github.com/dan-dealmeida/NorionAdvisorApp/actions/workflows/ci.yml/badge.svg)](https://github.com/dan-dealmeida/NorionAdvisorApp/actions/workflows/ci.yml)
[![.NET 9.0](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

> Enterprise B2B hardware recommendation and real-time pricing advisor built with **.NET 9.0**, **ASP.NET Core Razor Pages**, **Dapper**, and **MySQL**.

---

## About

In enterprise B2B hardware procurement, partners and resellers frequently struggle to match client infrastructure constraints to exact server part numbers and Brazilian regional tax pricing. Traditional static contact forms create long sales cycles and high drop-off rates.

**NorionAdvisorApp** turns hardware scoping into a guided self-serve workflow:

1. **Partner Authentication & Self-Service Recovery:** Email/password authentication backed by MySQL with a 6-digit email verification code flow for password resets.
2. **Company, State (UF), & Tax Branching:** Associates sessions with the partner's CNPJ and state (`SC` vs. interstate), dynamically prompting **Revenda** (Resale) vs. **Uso e Consumo** (Internal Use) when applicable to compute **DIFAL**.
3. **Project Registration:** Captures project name and end-client CNPJ with a generated project UUID for traceability.
4. **Dynamic Decision-Tree Quiz:** Database-driven multi-level questionnaire (`Menu` table) paired with an interactive HTML5 Canvas node-network animation reflecting quiz depth.
5. **Real-Time Pricing & Spec Export:** Resolves the recommended hardware `PartNumber`, displays product gallery images and tax-adjusted pricing, logs every simulation to `advisor_result`, dispatches an async SMTP summary email, and generates a downloadable **Termo de Referência** (`TermoDeReferencia.html`).

---

## User Flow

```mermaid
flowchart LR
    A[Login / Recovery] --> B[Select Company CNPJ]
    B --> C{UF != SC & has IE?}
    C -- Yes --> D[Resale vs. Internal Use]
    C -- No --> E[Project Details]
    D --> E
    E --> F[Dynamic Multi-Level Quiz]
    F --> G{Leaf Node}
    G -- "#PartNumber" --> H[Recommended Product & Pricing]
    G -- "#Outros" --> I[Custom Sales Contact Page]
    H --> J[Download Technical Spec & Log Result]
```

---

## Architecture & Tech Stack

- **Runtime & Framework:** .NET 9.0 (`net9.0`), ASP.NET Core Razor Pages & MVC
- **Data Access:** Dapper (`2.1.35`) with `MySql.Data` (`9.1.0`)
- **State Management:** ASP.NET Core Server-Side Session (`AddDistributedMemoryCache` + `HttpContext.Session`, 30-minute idle timeout, `HttpOnly` cookie)
- **Frontend:** Razor views (`.cshtml`), Bootstrap 5, Font Awesome 6, custom CSS, and HTML5 Canvas animations
- **Notifications:** `System.Net.Mail.SmtpClient` async email notifications for quote requests and password recovery codes

### Project Structure

```text
NorionAdvisorApp/
├── Controllers/            # MVC controllers (AccountController logout)
├── Helpers/                # Session validation and JSON deserialization helpers
├── Models/                 # Domain models (Produto, Familia, Empresa, Projeto, MenuItem, User)
├── Pages/                  # Razor Pages & PageModels for the full advisor workflow
│   ├── login.cshtml        # Partner sign-in
│   ├── ForgotPassword*     # Password recovery + VerifyCode + ResetPassword
│   ├── SelectCompanyModel* # Step 1: CNPJ & UF selection
│   ├── RevendaOrUso*       # Conditional tax purpose branching
│   ├── ProjectDetailsModel*# Step 2: Project name & end-client CNPJ
│   ├── QuizModel*          # Step 3: Dynamic multi-level hardware decision tree
│   ├── SeuProduto*         # Recommended product, pricing, DIFAL & TR download
│   └── ContactMessage*     # Custom-project sales handoff (#Outros)
├── Services/               # EmailService, MenuService, QuizEmailService
├── Utilities/              # 6-digit recovery CodeGenerator
├── database/               # Local MySQL schema (schema.sql) and demo seed (seed.example.sql)
├── wwwroot/                # Static assets, CSS, JS, and product/brand imagery
├── appsettings.example.json# Safe configuration template
├── Program.cs              # Service registration and HTTP middleware pipeline
└── NorionAdvisor.sln       # .NET solution file
```

---

## Enterprise Architecture Disclaimer

> **Note on Production Decoupling:**  
> This application was originally built to connect to **Norion Tecnologia's** internal MySQL catalog and commercial pricing matrices. All production credentials and proprietary data have been removed from this public repository. A clean [`database/schema.sql`](database/schema.sql) and sample [`database/seed.example.sql`](database/seed.example.sql) are included so you can spin up and evaluate the full application locally.

---

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- MySQL 8.0+ (local or Docker)

### 1. Clone the repository

```bash
git clone https://github.com/dan-dealmeida/NorionAdvisorApp.git
cd NorionAdvisorApp
```

### 2. Provision the local MySQL database

```bash
mysql -u root -p < database/schema.sql
mysql -u root -p < database/seed.example.sql
```

This creates the `norion` schema and seeds a demo partner account (`demo@example.com` / `Demo1234`), two sample companies (`SC` and `SP`), a sample product, and a 2-step decision tree.

### 3. Configure connection string & SMTP settings

Copy `appsettings.example.json` to `appsettings.Development.json` (ignored by Git) or configure values using `dotnet user-secrets` / environment variables:

```bash
cp appsettings.example.json appsettings.Development.json
```

Update the settings in `appsettings.Development.json`:

| Key | Description |
| :--- | :--- |
| `ConnectionStrings:DefaultConnection` | MySQL connection string pointing to the `norion` database |
| `EmailSettings:SmtpServer` | SMTP host (e.g., `smtp.gmail.com`) |
| `EmailSettings:SmtpPort` | SMTP port (default `587`) |
| `EmailSettings:SenderEmail` | Sender address used for notifications and recovery codes |
| `EmailSettings:SenderPassword` | SMTP password or app-specific password |
| `EmailSettings:NotificationRecipient` | Optional recipient email notified when a quiz finishes (leave empty to disable) |

### 4. Build and run

```bash
dotnet restore
dotnet build
dotnet run
```

Open `https://localhost:7089` (or `http://localhost:5259`) in your browser.

---

## Security

See [SECURITY.md](SECURITY.md) for the vulnerability disclosure process and implemented security controls (PBKDF2-SHA256 password hashing, cryptographically secure expiring recovery codes, organization-scoped session authorization, output encoding, and hardened cookies/headers).

---

## License

This project is licensed under the [MIT License](LICENSE).
