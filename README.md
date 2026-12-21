# Job Automation

Compare your résumé with a job description, see which requirements your experience supports, and review a tailored draft. Search for jobs, review applications by status, or export your tracker as a CSV. The API also supports cover letter generation.

**Try the résumé workflow first.** Paste a job description directly into the app. You can do this without connecting LinkedIn or submitting an application.

## What the results mean

Suppose a posting asks for C#, cloud deployments, and Kubernetes. Your résumé describes building a C# API and deploying it to Azure App Service. Here’s how to read the coverage report.

| Coverage | Example | What to do |
| --- | --- | --- |
| **Direct** | Your résumé explicitly mentions C#. | Keep the strongest example of that work. |
| **Partial** | Your Azure deployment may cover part of the cloud requirement. | Clarify what you deployed and what you owned. |
| **Gap** | The résumé gives no evidence of Kubernetes experience. | Add a real example if you have one. Otherwise, leave it out. |

The score measures skill coverage in the text. It cannot predict whether an employer will interview you. The app sets the revised score no lower than the original, so check the evidence for each skill even when the score stays the same.

## Run locally

You’ll need **Node.js 24** (or 22.x from 22.12 onward), **npm**, the **.NET 10 SDK**, **PowerShell 7.2+** for the commands below, and an OpenAI API key with access to the configured models. Clone the project once, then start both terminals in the `job-automation-public` directory.

```powershell
git clone https://github.com/agk246/job-automation-public.git
cd job-automation-public
```

### 1. Start the API

Use your own credentials. The following commands prompt for the API key without displaying it, generate a temporary JWT signing key, and put the SQLite database outside the repository.

```powershell
$env:OpenAI__ApiKey = Read-Host "OpenAI API key" -MaskInput
$env:Jwt__Key = [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$db = Join-Path $HOME "job-automation-local.db"
$env:ConnectionStrings__DefaultConnection = "Data Source=$db"

dotnet run --project backend/src/JobAutomation.API --launch-profile http
```

The API applies database migrations on startup. Open [the API reference](http://localhost:5049/scalar/v1) to verify it is running. The environment variables last for this terminal session. Generating a new signing key invalidates previous sign-ins.

### 2. Start the web app

In a second terminal, run the following commands.

```powershell
npm ci
npm start
```

Open [localhost:4200](http://localhost:4200) and register a local account.

### 3. Compare a résumé with a job

1. Choose **Resume** in the sidebar. Paste your résumé or upload a `.txt`, `.docx`, or text-based `.pdf` file.
2. Select **Paste Job Text** and paste a job description, or choose **Pick a Searched Job**.
3. Click **Optimize Resume**. Compare the evidence for each match with your original résumé.
4. Check every claim, date, and metric. Download the draft as `.doc` or `.txt` once it reflects your experience.

**Other workflows**

- **Multi-Role Versions** generates several drafts for different roles from one résumé.
- **Market Skills** groups discovered skills by category.
- **Applications** lets you mark a job as applied, review a tailored résumé, and export the filtered list as a CSV.

> **Privacy** · AI features send relevant résumé and job text to OpenAI and may incur API charges. Start with fictional or redacted examples. Keep API keys, signing keys, database files, and browser sessions out of Git.

## Optional LinkedIn search

The job search workflow uses Playwright and requires a separate LinkedIn setup. After building the API, install Chromium from the repository root.

```powershell
pwsh ./backend/src/JobAutomation.API/bin/Debug/net10.0/playwright.ps1 install chromium
```

Open **Settings** to configure your own session before using **Job Search**. The app can store platform credentials and cookies in its local database. Keep the database and browser profile private, and use the integration only where permitted.

## How it works

The [optimizer](backend/src/JobAutomation.Application/Resume/Commands/OptimizeResumeCommand.cs) extracts job requirements and looks for evidence in the résumé. The [semantic matcher](backend/src/JobAutomation.Application/Resume/Pipeline/SemanticSkillMatcher.cs) compares embeddings to find related experience when the wording differs. The API saves each generated version in SQLite.

| Component | Responsibility |
| --- | --- |
| [Angular 21 web app](src/app/) | Registration, dashboard, résumé editor, job search, and application tracking |
| [ASP.NET Core API](backend/src/JobAutomation.API/) | Authentication, HTTP endpoints, and startup migrations |
| [Application layer](backend/src/JobAutomation.Application/) | Extracts job requirements, matches skills, and coordinates résumé generation |
| [AI services](backend/src/JobAutomation.AI/) | Uses Semantic Kernel with OpenAI for text generation and embeddings |
| [Infrastructure](backend/src/JobAutomation.Infrastructure/) | Stores data in SQLite through EF Core and runs background jobs with Hangfire |
| [Browser automation](backend/src/JobAutomation.Automation/) | Manages Playwright browser sessions for LinkedIn workflows |

## Build and test

Run these commands from the repository root after installing dependencies. The production frontend expects the API at `/api` on the same origin. For local development, `npm start` uses port `5049` for API calls.

```powershell
npm run build
npm test -- --watch=false
dotnet build backend/src/JobAutomation.API
dotnet test backend/tests/JobAutomation.Tests
```

## Troubleshooting

| Symptom | Check |
| --- | --- |
| The API stops at startup | Set `OpenAI__ApiKey` and `Jwt__Key` in the same terminal as `dotnet run`. Check that the SQLite directory is writable. |
| The UI cannot reach the API | Confirm the API is listening on port `5049`. The [Angular development configuration](src/environments/environment.ts) uses `http://localhost:5049/api`. |
| **Optimize Resume** is disabled | Enter at least 50 characters of résumé text. For a pasted job description, enter more than 50 characters. |
| Sign-in stops working after a restart | Sign in again if the JWT signing key changed. |
| Job Search asks for setup | Connect your own LinkedIn session or use **Paste Job Text** in the résumé editor. |
