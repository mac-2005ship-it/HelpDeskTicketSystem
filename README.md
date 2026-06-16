# Help Desk Ticket System

A desktop application built with **C# (.NET 10)** and **Windows Forms (WinForms)** backed by **Microsoft SQL Server**.

---

## What Changed (v2 — .NET 10 upgrade)

| Area | Change |
|------|--------|
| Runtime | Upgraded from .NET 9 → **.NET 10** |
| Charting | Added **LiveCharts2** (`LiveChartsCore.SkiaSharpView.WinForms`) — new **Charts** sidebar section with Pie chart (Tickets by Status) and Bar chart (Tickets by Priority) |
| Resources | Added `App.WindowsApp/Resources/Icons/` folder — all icons are **embedded resources** loaded via `AppIcons.Get()`, never hard-coded paths |
| Async | All `GetAll*` methods now have `GetAllAsync()` counterparts; views use `async/await` for non-blocking data loads |
| Status Bar | `DashboardForm` now has a **StatusStrip** showing active section, record count, and current time |
| Column Sorting | All DataGridViews support clicking column headers to sort ascending / descending |
| SQL | Removed FK constraints from `Tickets` and `Responses` tables (per project spec) |

---

## Project Structure

```
HelpDeskTicketSystem/
├── HelpDeskTicketSystem.sln
├── HelpDeskDB_Setup.sql
│
├── App.Core/                        ← Business Logic Layer
│   ├── Enums/
│   │   ├── TicketStatus.cs
│   │   └── TicketPriority.cs
│   ├── Models/
│   │   ├── User.cs, Admin.cs, Ticket.cs, Response.cs
│   ├── Interfaces/
│   │   ├── IUserService.cs          ← includes GetAllUsersAsync()
│   │   ├── IAdminService.cs         ← includes GetAllAdminsAsync()
│   │   ├── ITicketService.cs        ← includes GetAllTicketsAsync()
│   │   └── IResponseService.cs      ← includes GetAllResponsesAsync()
│   └── Services/
│       ├── UserService.cs, AdminService.cs
│       ├── TicketService.cs, ResponseService.cs
│
└── App.WindowsApp/                  ← Presentation Layer
    ├── Program.cs
    ├── App.config                   ← connection string here
    ├── Resources/
    │   ├── AppIcons.cs              ← static helper: AppIcons.Get("name")
    │   └── Icons/                   ← PNG icons (EmbeddedResource)
    │       ├── dashboard.png, tickets.png, users.png
    │       ├── admins.png, responses.png, chart.png
    │       ├── add.png, edit.png, view.png, delete.png, refresh.png
    │       └── app.png
    ├── Forms/
    │   ├── FormModeEnums.cs
    │   ├── DashboardForm            ← shell + sidebar + StatusStrip
    │   ├── TicketForm, UserForm, AdminForm, ResponseForm
    └── Views/
        ├── DashboardView            ← summary stats + GDI+ charts (async)
        ├── LiveChartView            ← LiveCharts2 Pie + Bar charts
        ├── TicketView               ← async load, search, status filter, sort
        ├── UserView                 ← async load, search, sort
        ├── AdminView                ← async load, search, sort
        └── ResponseView             ← async load, search, sort
```

---

## Setup Instructions

### 1. Prerequisites
- Visual Studio 2022 (v17.12+) or Rider with **.NET 10 SDK** installed
- SQL Server (LocalDB / Express / Developer Edition)

### 2. Database Setup
1. Open **SQL Server Management Studio (SSMS)** or **Azure Data Studio**
2. Connect to your SQL Server instance
3. Run `HelpDeskDB_Setup.sql`

### 3. Configure Connection String
Edit `App.WindowsApp/App.config`:
```xml
<connectionStrings>
  <add name="HelpDeskDB"
       connectionString="Server=YOUR_SERVER;Database=HelpDeskDB;Trusted_Connection=True;TrustServerCertificate=True;"
       providerName="Microsoft.Data.SqlClient" />
</connectionStrings>
```
Replace `YOUR_SERVER` (e.g. `localhost`, `.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB`).

### 4. Build & Run
```bash
dotnet build HelpDeskTicketSystem.sln
dotnet run --project App.WindowsApp
```
Or open in Visual Studio → set `App.WindowsApp` as startup project → F5.

### 5. Replacing Icons
Drop new PNG files into `App.WindowsApp/Resources/Icons/` keeping the same filenames. The `AppIcons.Get("name")` helper loads them as embedded resources at runtime — no path changes needed in code.

---

## Feature Checklist (per spec)

### Required ✅
- [x] App.Core with models, interfaces, services
- [x] App.WindowsApp referencing App.Core
- [x] 4 entity models (User, Admin, Ticket, Response)
- [x] SQL Server via Visual Studio SQL Server Object Explorer
- [x] 4 tables with NVARCHAR PKs, **no FK constraints at DB level**
- [x] Connection string in App.config
- [x] One DbService per entity implementing the interface
- [x] All 5 CRUD methods (GetAll, GetById, Add, Update, Delete)
- [x] SqlParameter throughout — no string concatenation
- [x] `using` blocks on all connections
- [x] MainForm (DashboardForm) with side-panel navigation
- [x] One UserControl per entity
- [x] DataGridView with BindingSource
- [x] Toolbar buttons: Add, Edit, View, Delete, Refresh
- [x] Mode-driven forms (Add / Edit / View enum)
- [x] Validation with MessageBox feedback
- [x] Confirm-before-delete (Yes/No dialog)
- [x] **LiveCharts2** — 2 chart types (Pie + Bar) from real DB data, refresh after data changes

### Recommended ✅
- [x] Search + dropdown filter (Tickets: text search + status combo; others: text search)
- [x] Dashboard with summary statistics + GDI+ charts
- [x] **Async** — `GetAllAsync()` used by all list views
- [x] **Status bar** — section name, record count, current time
- [x] **Column sorting** — click header to sort ascending/descending

---

## Technology Stack

| Component     | Technology                        |
|---------------|-----------------------------------|
| Language      | C# (.NET 10)                      |
| UI Framework  | Windows Forms (WinForms)          |
| Database      | Microsoft SQL Server              |
| Data Access   | Microsoft.Data.SqlClient (ADO.NET)|
| Charting      | LiveChartsCore.SkiaSharpView.WinForms |
| Icons         | Embedded PNG resources (AppIcons) |
| Configuration | App.config / ConfigurationManager |
| Target OS     | Windows                           |
