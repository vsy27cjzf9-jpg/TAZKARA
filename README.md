
# TAZKARA

### Secure Event Management & Electronic Ticketing Platform

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10.0-512BD4?style=for-the-badge)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-In_Development-blue?style=for-the-badge)

## Overview

TAZKARA is a secure web-based event management and electronic ticketing platform developed using C#, ASP.NET Core MVC, Entity Framework Core and PostgreSQL.

The platform allows customers to discover events, reserve tickets, complete simulated payments and obtain electronic tickets with unique QR codes and downloadable PDF documents.

TAZKARA emphasizes cybersecurity, data integrity, secure authentication, transactional consistency and object-oriented software design.

## Project Objectives

- Digitize event discovery and ticket reservations.
- Provide a secure electronic ticketing system.
- Prevent duplicate payments and ticket overselling.
- Protect customer accounts and personal information.
- Implement role-based access control.
- Maintain consistent financial and inventory records.
- Provide a modern and responsive user experience.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Business logic and object-oriented programming |
| .NET 10 | Application runtime |
| ASP.NET Core MVC | Web application framework |
| Razor | Dynamic server-rendered views |
| Entity Framework Core | Object-relational mapping |
| PostgreSQL | Relational database |
| Npgsql | PostgreSQL database provider |
| ASP.NET Core Identity | Authentication and authorization |
| QRCoder | QR code generation |
| QuestPDF | Electronic ticket PDF generation |
| HTML5 | Page structure |
| CSS3 | Responsive user interface |
| JavaScript | Client-side interactions |
| Bootstrap | Frontend components |
| Git & GitHub | Version control |
| Visual Studio Code | Development environment |

## User Roles

| Role | Responsibilities | Status |
|---|---|---|
| Client | Discover events, reserve tickets, pay and download tickets | Implemented |
| Organizer | Create and manage events, ticket categories and sales | Planned |
| Agent | Verify electronic tickets and control event access | Planned |
| Admin | Manage users, roles and platform operations | Role configured; dashboard planned |

## Implemented Features

### Authentication and Authorization

- User registration and login.
- ASP.NET Core Identity integration.
- Secure password hashing.
- Password complexity requirements.
- Account lockout protection.
- Role-based authorization.
- Secure authentication cookies.
- Active account verification.

### Event Discovery

- Dynamic event catalogue.
- Event categories.
- Search functionality.
- City and category filters.
- Detailed event information.
- Real-time ticket availability.
- Standard and VIP ticket categories.
- Responsive event cards.

### Reservation Management

- Multiple ticket categories per reservation.
- Server-side price calculation.
- Ticket quantity validation.
- Automatic inventory reservation.
- Fifteen-minute payment deadline.
- Reservation expiration countdown.
- Automatic expiration background service.
- Automatic release of expired reserved inventory.

### Simulated Payment System

- Server-side payment processing.
- Unique payment references.
- Transactional payment confirmation.
- Duplicate payment protection.
- Reservation ownership verification.
- Payment expiration verification.
- Financial consistency checks.
- Automatic ticket generation.

All payments are simulated for educational purposes. No real banking transactions or credit card information are processed.

### Electronic Ticketing

- Individual electronic ticket generation.
- Cryptographically secure ticket codes.
- 256-bit random ticket identifiers.
- Unique QR codes.
- Ticket status management.
- Secure QR code access.
- Downloadable PDF tickets.
- Reservation and event information on each ticket.

### Client Dashboard

- Personalized client workspace.
- Reservation history.
- Electronic ticket history.
- Total expenditure statistics.
- Reservation status indicators.
- Ticket status indicators.
- Reservation and ticket filters.
- QR code visualization.
- PDF ticket downloads.
- Resume pending payments.

## Software Architecture

TAZKARA follows the Model-View-Controller architecture with a dedicated service layer.

```text
Client Browser
      |
      v
ASP.NET Core MVC Controllers
      |
      v
Business Services
      |
      v
Entity Framework Core
      |
      v
PostgreSQL Database
```

### Architecture Responsibilities

- Models: domain entities and business rules.
- Views: Razor-based user interfaces.
- Controllers: HTTP requests and application workflows.
- ViewModels: structured presentation data.
- Services: reservation, payment and ticketing operations.
- Data: database context and initialization.
- PostgreSQL: persistent storage and data integrity.

## Project Structure

```text
Tazkara/
|
|-- Controllers/
|   |-- AccountController.cs
|   |-- HomeController.cs
|   |-- EventsController.cs
|   |-- ReservationsController.cs
|   |-- PaymentsController.cs
|   |-- TicketsController.cs
|   `-- ClientController.cs
|
|-- Data/
|   |-- ApplicationDbContext.cs
|   |-- IdentitySeeder.cs
|   `-- DemoDataSeeder.cs
|
|-- Models/
|   |-- ApplicationUser.cs
|   |-- Category.cs
|   |-- Event.cs
|   |-- TicketType.cs
|   |-- Reservation.cs
|   |-- ReservationLine.cs
|   |-- Payment.cs
|   |-- Ticket.cs
|   |-- TicketValidation.cs
|   |-- AgentAssignment.cs
|   |-- Notification.cs
|   `-- Enums/
|
|-- Services/
|   |-- ReservationService.cs
|   |-- ReservationExpirationService.cs
|   |-- ReservationExpirationWorker.cs
|   |-- PaymentService.cs
|   |-- QrCodeService.cs
|   `-- TicketPdfService.cs
|
|-- ViewModels/
|-- Views/
|   |-- Account/
|   |-- Home/
|   |-- Events/
|   |-- Reservations/
|   |-- Payments/
|   |-- Client/
|   `-- Shared/
|
|-- Migrations/
|-- wwwroot/
|   |-- css/
|   `-- js/
|
|-- Program.cs
|-- Tazkara.csproj
`-- README.md
```

## Database Design

The PostgreSQL database contains the following business entities:

| Entity | Description |
|---|---|
| ApplicationUser | User accounts |
| Category | Event classification |
| Event | Event information |
| TicketType | Ticket categories, prices and inventory |
| Reservation | Customer reservations |
| ReservationLine | Reserved ticket quantities |
| Payment | Simulated payment transactions |
| Ticket | Individual electronic tickets |
| TicketValidation | Ticket verification records |
| AgentAssignment | Agent-to-event assignments |
| Notification | User notifications |

ASP.NET Core Identity tables manage users, roles, claims and authentication-related data.

## Business Workflow

```mermaid
flowchart TD
    A[Discover Events] --> B[Select Event]
    B --> C[Select Tickets]
    C --> D[Create Reservation]
    D --> E[Reserve Inventory]
    E --> F{Payment Completed?}
    F -->|Yes| G[Confirm Payment]
    G --> H[Update Sold Inventory]
    H --> I[Generate Electronic Tickets]
    I --> J[Generate QR Codes]
    J --> K[Download PDF Tickets]
    F -->|Deadline Exceeded| L[Expire Reservation]
    L --> M[Release Reserved Inventory]
```

## Reservation Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Pending
    Pending --> Confirmed : Successful payment
    Pending --> Expired : Payment deadline exceeded
    Pending --> Cancelled : Cancellation
    Confirmed --> [*]
    Expired --> [*]
    Cancelled --> [*]
```

## Cybersecurity

Security is a central component of TAZKARA.

### Authentication Security

- Secure password hashing through ASP.NET Core Identity.
- Password complexity enforcement.
- Account lockout after repeated failed login attempts.
- Role-based access control.
- Secure session cookies.
- HTTPS support.

### Application Security

- Anti-CSRF token validation.
- Server-side input validation.
- Protection against insecure direct object references.
- Resource ownership verification.
- Restricted access to electronic tickets.
- Secure QR code generation.
- Parameterized database access through Entity Framework Core.
- Server-side financial calculations.

### Transaction Security

- Serializable database transactions.
- Atomic payment and ticket generation.
- Duplicate payment protection.
- Concurrent transaction conflict handling.
- Automatic transaction rollback.
- Inventory consistency validation.

### Data Protection

- HttpOnly authentication cookies.
- Secure cookie configuration.
- SameSite cookie protection.
- Restricted access to customer records.
- Sensitive configuration stored outside source code.

## Testing and Validation

The following scenarios have been tested during development:

| Test | Result |
|---|---|
| Application compilation | Passed |
| User authentication | Passed |
| Event discovery | Passed |
| Reservation creation | Passed |
| Automatic reservation expiration | Passed |
| Simulated payment processing | Passed |
| Duplicate payment detection | Passed |
| Concurrent duplicate payment scenario | Passed |
| Financial consistency | Passed |
| Inventory consistency | Passed |
| Electronic ticket generation | Passed |
| QR code uniqueness checks | Passed |
| PDF ticket generation | Passed |
| Customer resource isolation | Passed |
| Unauthorized payment scenario | Passed |
| CSRF protection | Passed |
| Expired payment rejection | Passed |
| Secure cookie inspection | Passed |

These results represent development-stage functional, database and security checks, not an independent security audit.

Additional concurrency, authorization and deployment security tests remain planned.

## Installation

### Prerequisites

- .NET 10 SDK or a compatible SDK.
- ASP.NET Core 10 runtime.
- PostgreSQL.
- Git.
- Visual Studio Code or another compatible IDE.

### Clone the Repository

```bash
git clone <repository-url>
cd Tazkara
```

### Restore Dependencies

```bash
dotnet restore
```

### Configure PostgreSQL

Create a PostgreSQL database named:

```text
tazkara_db
```

Configure the connection string using .NET User Secrets:

```bash
dotnet user-secrets init
```

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=tazkara_db;Username=YOUR_USERNAME;Password=YOUR_PASSWORD"
```

Configure development administrator credentials:

```bash
dotnet user-secrets set "BootstrapAdmin:Email" "YOUR_ADMIN_EMAIL"
dotnet user-secrets set "BootstrapAdmin:Password" "YOUR_SECURE_PASSWORD"
```

Never commit real credentials or database passwords.

### Apply Database Migrations

Install the EF Core CLI if necessary:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

Apply migrations:

```bash
dotnet ef database update
```

### Configure HTTPS

```bash
dotnet dev-certs https --trust
```

### Build and Run

```bash
dotnet build
dotnet run
```

Development URLs:

```text
https://localhost:7109
http://localhost:5140
```

Actual ports may depend on the local launch configuration. HTTPS is recommended.

## User Interface

TAZKARA features a modern dark interface designed around:

- Black and midnight-blue backgrounds.
- Electric-blue accents.
- Responsive layouts.
- Interactive event cards.
- Professional authentication pages.
- Electronic ticket cards.
- Personalized customer dashboards.
- Accessible navigation and status indicators.

## Organizer Management Module

The organizer module provides a dedicated workspace for managing events, ticket categories, pricing, capacity, and publication.

### Implemented Features

- Dedicated organizer dashboard with event and revenue indicators.
- Event creation and editing with server-side validation.
- Event lifecycle management using draft and published statuses.
- Dynamic ticket categories, including Standard, VIP, and Premium.
- Custom ticket pricing and capacity allocation.
- Visual representation of ticket capacity distribution.
- Prevention of duplicate ticket categories and capacity overflow.
- Event publication backend with business-rule validation.
- Publication interface with confirmation dialog.
- Responsive dark-themed organizer interface.

### Security and Data Integrity

- Role-based authorization using ASP.NET Core Identity.
- Organizer ownership verification.
- Protection against unauthorized event modifications.
- Anti-forgery token validation for POST operations.
- Server-side validation of submitted information.
- Serializable PostgreSQL transactions for critical operations.
- Secure event status transitions through encapsulated domain methods.
- Prevention of ticket configuration changes after publication.

### Current Development Status

| Module | Status |
|---|---|
| Authentication and authorization | Implemented |
| Public event catalog | Implemented |
| Event details | Implemented |
| Reservation management | Implemented |
| Simulated payments | Implemented |
| Electronic tickets and QR codes | Implemented |
| PDF ticket generation | Implemented |
| Client dashboard | Implemented |
| Organizer dashboard | Implemented |
| Event creation and editing | Implemented |
| Ticket pricing and capacity management | Implemented |
| Event publication | Implemented — testing pending |
| Event cancellation and refunds | Planned |
| Advanced organizer analytics | Planned |
| Agent assignment | Planned |
| QR code ticket validation | Planned |
| Administration dashboard | Planned |
| Final security audit | Planned |

### Development Milestone — December 25, 2026

The organizer management module has reached its event publication stage. Event creation, editing, ticket configuration, and capacity management have been implemented and functionally tested.

The publication backend compiles successfully, and the publication interface is operational. End-to-end publication testing, concurrent-operation testing, and additional security validation remain pending.

The next development milestone will focus on completing event publication, cancellation workflows, organizer analytics, and agent management.

> TAZKARA is an academic project under active development. Payments are simulated, and the application is not yet intended for production deployment.

## Development Roadmap

### Completed

- [x] Project initialization
- [x] PostgreSQL database architecture
- [x] Authentication and authorization
- [x] Domain models and business rules
- [x] Dynamic event catalogue
- [x] Event details
- [x] Reservation management
- [x] Automatic reservation expiration
- [x] Simulated payments
- [x] Electronic ticket generation
- [x] QR code generation
- [x] PDF ticket downloads
- [x] Client dashboard
- [x] Initial payment security tests

### Upcoming

- [ ] Organizer dashboard
- [ ] Event creation and modification
- [ ] Ticket category management
- [ ] Event publication and cancellation
- [ ] Organizer sales analytics
- [ ] Agent assignment
- [ ] Agent dashboard
- [ ] QR code scanning and ticket validation
- [ ] Duplicate ticket usage prevention
- [ ] Administration dashboard
- [ ] Notification workflows
- [ ] Cancellation and refund workflows
- [ ] Additional security and concurrency testing
- [ ] Production deployment

## Academic Context

TAZKARA is an academic software engineering project developed to demonstrate practical knowledge of:

- Object-oriented programming.
- C# application development.
- ASP.NET Core MVC.
- Relational database design.
- UML and software architecture.
- Transaction management.
- Web application cybersecurity.
- Full-stack development.

## Author

**Hiba Sabri**

Third-Year IT Engineering Student

Interests: Software Engineering, Cybersecurity and Secure Application Development.

## Project Status

Actively under development.

The customer reservation, simulated payment and electronic ticketing modules are implemented. Organizer, agent and administration interfaces are part of the upcoming development phases.

---

**TAZKARA — Your next experience starts here.**
