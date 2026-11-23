# APCAL — ANSI/ASQ Z1.4 Pharmaceutical Sampling & Quality Assurance Platform

[![Next.js](https://img.shields.io/badge/Next.js-16.1.6-black?style=for-the-badge&logo=next.js&logoColor=white)](https://nextjs.org/)
[![React](https://img.shields.io/badge/React-19.2-61DAFB?style=for-the-badge&logo=react&logoColor=black)](https://react.dev/)
[![TypeScript](https://img.shields.io/badge/TypeScript-5.0-3178C6?style=for-the-badge&logo=typescript&logoColor=white)](https://www.typescriptlang.org/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16+-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-v4-06B6D4?style=for-the-badge&logo=tailwindcss&logoColor=white)](https://tailwindcss.com/)
[![Compliance](https://img.shields.io/badge/Compliance-GAMP_5_%7C_21_CFR_Part_11-darkgreen?style=for-the-badge)](https://ispe.org/publications/guidance-documents/gamp-5)

**APCAL** is an enterprise-grade Quality Assurance (QA) and statistical quality control web platform engineered for pharmaceutical and sterile manufacturing environments. Built on the **ANSI/ASQ Z1.4 (ISO 2859-1)** international standard, APCAL automates sampling plan derivation, batch defect evaluation, and quality inspection reporting while strictly adhering to pharmaceutical data integrity principles (**GAMP 5** and **FDA 21 CFR Part 11** guidelines).

---

## 📌 Problem & Value Proposition

In regulated pharmaceutical production (e.g., injectable solutions, ampoules, vials, and oral dosages), manual sampling plan lookup from static tables introduces significant risks of human calculation error, inconsistent decision-making, and audit trail gaps.

**APCAL solves this by delivering:**
* **Automated Decision Engine**: Instantly resolves lot code letters, sample sizes ($n$), and Accept/Reject ($Ac$/$Re$) criteria across all 7 inspection levels and 3 inspection severities.
* **Dynamic Transition Rules (*Switching Rules*)**: Enforces automated transitions between **Normal**, **Tightened**, and **Reduced** inspection levels, including automatic *revert-to-normal* warnings when defect counts land in the $Ac$–$Re$ gap per ANSI Z1.4 Table II-C.
* **GxP-Grade Data Integrity**: Protects batch records with strict audit logging, continuous NTP server-time drift monitoring, brute-force account lockout, and automated idle session timeouts.

---

## 🏗️ System Architecture

The application adopts a decoupled, micro-service-ready architecture separating the reactive client portal from a high-performance, compliant API backend:

```text
┌────────────────────────────────────────────────────────┐
│               Frontend (Next.js 16)                    │
│   • React 19 + TypeScript + Tailwind CSS v4            │
│   • Client-side session timeout & inactivity modal     │
│   • Interactive QA tabs & dynamic CSV report export    │
└──────────────────────────┬─────────────────────────────┘
                           │ HTTP REST (JWT Bearer Auth)
                           ▼
┌────────────────────────────────────────────────────────┐
│            Backend (ASP.NET Core Web API)              │
│   • ANSI/ASQ Z1.4 Statistical Calculation Engine       │
│   • RBAC + BCrypt + Dual JWT / Refresh Token Service   │
│   • Background Hosted Service (NTP Time Synchronization)│
│   • GAMP 5 Immutable Audit Trail Service               │
└──────────────────────────┬─────────────────────────────┘
                           │ Entity Framework Core (Npgsql)
                           ▼
┌────────────────────────────────────────────────────────┐
│                 PostgreSQL Database                    │
│   • Custom Enum Mapping (UnitType, ContainerType, etc.)│
│   • Normalized relational schema for inspections & logs│
└────────────────────────────────────────────────────────┘
```

---

## ✨ Key Features & Capabilities

### 1. 📊 ANSI/ASQ Z1.4 Statistical Sampling Engine
* **Full Coverage of Inspection Levels**: Supports all 7 ANSI inspection levels:
  * **Special Levels**: S-1, S-2, S-3, S-4 (for destructive or costly testing)
  * **General Levels**: General I, General II (default), General III
* **Inspection Severity Modes**:
  * **Normal Inspection** (ANSI Z1.4 Table II-A)
  * **Tightened Inspection** (ANSI Z1.4 Table II-B)
  * **Reduced Inspection** (ANSI Z1.4 Table II-C)
* **Gap-Zone Detection**: Detects when defect counts land between Acceptable ($Ac$) and Rejection ($Re$) thresholds in Reduced mode, triggering mandatory notices to return to Normal inspection for subsequent lots.

### 2. 🔍 Defect Categorization & Decisioning
* Standardized pharmaceutical **Acceptable Quality Limit (AQL)** criteria:
  * 🔴 **Critical Defect (AQL 0%)**: Foreign particulate matter, vial/ampoule leakages, microbial contamination ($Ac=0$, any $\ge 1$ leads to immediate rejection).
  * 🟠 **Major Defect (AQL 2.5%)**: Functional defects, unreadable batch/expiry printing, hairline cracks, loose seals.
  * 🟢 **Minor Defect (AQL 4.0%)**: Superficial cosmetic issues, packaging dents, minor label misalignments.
* Instant visual verdict banner (**ACCEPT / REJECT**) with comprehensive justification breakdowns.

### 3. 📋 Digital QC Inspection Sheets & Findings Log
* Record multi-container problem findings per batch (Date, Product Code, Batch Number, Location, Container Type, Finding Counts, Descriptions).
* Real-time calculation of defect ratios relative to total sample size.
* Instant **CSV Report Export** for batch documentation and manufacturing release review.

### 4. 🛡️ GAMP 5 & Regulatory Data Integrity Controls
* **Dual-Token Authentication**: 15-minute short-lived JWT Access Tokens paired with 7-day secure, HTTP-only Refresh Tokens stored in PostgreSQL.
* **Account Lockout Protection**: Automatically locks user accounts for 15 minutes after 5 consecutive failed login attempts to thwart brute-force attacks. Includes administrative unlock capabilities.
* **Inactivity Session Guardian**: Client-side countdown modal warning users of pending session termination during idle periods.
* **NTP Server Time Drift Monitoring**: An ASP.NET Core `BackgroundService` periodically queries NTP servers (e.g., `pool.ntp.org`), logging offset drift in milliseconds and generating alerts to prevent timestamp tampering.
* **Immutable Audit Trail**: Mandatory justification logging for sensitive operations (such as system time adjustments or role elevations).

---

## 💻 Tech Stack

| Domain | Technology | Description |
|---|---|---|
| **Frontend Framework** | **Next.js 16.1 (App Router)** | Modern SSR/Client architecture with React 19 & TypeScript |
| **Styling & UI** | **Tailwind CSS v4 + Radix UI** | CSS-first configuration, accessible headless primitives, Lucide icons |
| **Backend API** | **ASP.NET Core (.NET 10 / C#)** | High-throughput, strongly-typed RESTful Web API |
| **ORM & Data Access** | **Entity Framework Core 10** | Database-first & code-first migrations with connection pooling |
| **Database** | **PostgreSQL** | Relational database with Npgsql custom PostgreSQL enum mappings |
| **Security & Auth** | **JWT Bearer + BCrypt** | Tokenized authorization with RBAC (Role-Based Access Control) |
| **Compliance Services** | **Hosted Background Workers** | Automated NTP time-drift sync and system audit logging |

---

## 🚀 Getting Started

Follow these instructions to set up and run APCAL on your local development machine.

### Prerequisites

Ensure you have the following installed:
* [Node.js (v20+ LTS)](https://nodejs.org/)
* [.NET SDK (v9.0 or v10.0)](https://dotnet.microsoft.com/download)
* [PostgreSQL (v15+)](https://www.postgresql.org/download/)
* [Git](https://git-scm.com/)

---

### Step 1: Clone the Repository

```bash
git clone https://github.com/AnselmusErik/APCAL.git
cd APCAL
```

---

### Step 2: Database Configuration

1. Create a new database in PostgreSQL named `apotek_sample`:
   ```sql
   CREATE DATABASE apotek_sample;
   ```
2. Verify or update the connection string in [`Apotech.Backend/appsettings.json`](./Apotech.Backend/appsettings.json):
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=apotek_sample;Username=postgres;Password=YOUR_PASSWORD"
     }
   }
   ```
3. *(Alternative)* If initializing schema manually, you may run [`Apotech.Backend/schema.sql`](./Apotech.Backend/schema.sql) directly against the database.

---

### Step 3: Run the Backend (C# ASP.NET Core)

1. Navigate to the backend directory:
   ```bash
   cd Apotech.Backend
   ```
2. Apply Entity Framework migrations (this also seeds default roles and an administrative account):
   ```bash
   dotnet ef database update
   ```
3. Start the Web API server:
   ```bash
   dotnet run
   ```
   > The backend server will start and listen at **`http://localhost:5075`**. Swagger / OpenAPI documentation is available at `http://localhost:5075/openapi/v1.json`.

---

### Step 4: Run the Frontend (Next.js)

1. Open a new terminal window and navigate to the frontend folder:
   ```bash
   cd apotech-max
   ```
2. Install frontend dependencies:
   ```bash
   npm install
   ```
3. Start the development server:
   ```bash
   npm run dev
   ```
   > The frontend will launch at **`http://localhost:3000`**.

---

### 🔑 Default QA Admin Account

The backend automatically seeds an initial QA administrator account upon database migration:

* **Email**: `adminQA@dankos.com`
* **Password**: `Dankos2026`
* **Role**: `ADMIN`

---

## 📡 REST API Reference

| Method | Endpoint | Description | Access |
|---|---|---|---|
| `POST` | `/api/ansi/sampling-plan` | Calculates code letter, sample size, and $Ac$/$Re$ limits | Public / Auth |
| `POST` | `/api/ansi/evaluate` | Evaluates defect counts against active sampling limits | Public / Auth |
| `GET` | `/api/ansi/references` | Returns ANSI Table I, II-A, II-B, II-C & defect guidelines | Public |
| `POST` | `/api/history/sampling` | Persists a completed inspection calculation | Authorized |
| `GET` | `/api/history/sampling` | Retrieves historical inspection records (filterable) | Authorized |
| `POST` | `/api/verification` | Submits batch problem verification sheet with findings | Authorized |
| `GET` | `/api/system/time` | Returns server UTC time and NTP synchronization offset | Authorized |
| `PUT` | `/api/system/time-config` | Updates NTP server parameters (requires GAMP 5 reason) | Admin Only |
| `POST` | `/api/auth/login` | Authenticates user and issues access & refresh tokens | Public |
| `POST` | `/api/users/{id}/unlock` | Unlocks user accounts locked by failed login attempts | Admin Only |

---

## 📜 Compliance Standards

* **ANSI/ASQ Z1.4-2008 (R2021)**: Sampling Procedures and Tables for Inspection by Attributes.
* **ISO 2859-1:1999**: Sampling procedures for inspection by attributes — Part 1: Sampling schemes indexed by acceptance quality limit (AQL) for lot-by-lot inspection.
* **ISPE GAMP 5**: A Risk-Based Approach to Compliant GxP Computerized Systems.
* **FDA 21 CFR Part 11**: Electronic Records, Electronic Signatures, and System Audit Trails.

---

## 👤 Author

* **Anselmus Erik**
  * GitHub: [@AnselmusErik](https://github.com/AnselmusErik)
  * Email: [anselmuserik21@gmail.com](mailto:anselmuserik21@gmail.com)

---

## 📄 License

This project is released under the [MIT License](LICENSE).
