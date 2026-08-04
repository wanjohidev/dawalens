## About

DawaLens is a web application that searches the OpenFDA API for drug label information, caches results locally, generates a downloadable PDF from the results and sends it on email.

## Live Demo

- [DawaLens](https://dawalens.up.railway.app)

  *Note: Since it is hosted on Render's free tier, the first request after inactivity may take 45-60s to wake the service.*
  
## Features

- Search drug labels via the (public, free) OpenFDA API
- Cache search results in SQLite to reduce external API calls
- Generate PDF drug labels with QuestPDF
- Email the generated PDFs via Resend
- Responsive single-page frontend (Semantic HTML5, PicoCSS, vanilla JS)

## Tech Stack

**Backend:** C#, .NET 10, ASP.NET Core Web API, Entity Framework Core, SQLite, QuestPDF, Resend

**Frontend:** Semantic HTML5, PicoCSS, vanilla JavaScript

## Architecture

Layered, with clear separation of concerns:

- **Controllers** — handle HTTP requests
- **Services** — handle business logic
- **Repositories** — handle caching and data access
- **External Integrations** (OpenFDA API, Resend) — encapsulated behind services (DrugService, ResendEmailService), so providers can be swapped without changing controllers

## Workflow

1. User searches for a drug
2. Backend checks the SQLite cache
3. If uncached, data is fetched from the OpenFDA API, deserialized into a DTO, and cached
4. Result is returned to the frontend
5. A PDF can be generated from the result
6. The PDF can be emailed to a given address

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A [Resend](https://resend.com) API key

### Local Development - Setup

```bash
git clone https://github.com/wanjohidev/dawalens.git
cd dawalens
dotnet restore
```

Configure secrets (local dev):

```bash
dotnet user-secrets set "Resend:ApiKey" "your_resend_api_key"
```

### Local Development - Run

```bash
dotnet run
```

Swagger UI available at `/swagger` in development.

## API Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/drug/search?drugName={drugName}` | Search and retrieve drug label information by name |
| `POST` | `/api/drug/createpdf?drugName={drugName}` | Generate a PDF document containing drug label information |
| `GET` | `/api/drug/getpdf?drugName={drugName}` | Download the generated PDF document for a specific drug |
| `POST` | `/api/drug/sendemail?drugName={drugName}&email={email}` | Email the generated drug label PDF to a given email address |
| `POST` | `/api/drug/previewpdf?drugName={drugName}` | Launch a live visual preview of the drug label PDF template (Development only) |

