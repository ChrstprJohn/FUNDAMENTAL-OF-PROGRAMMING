# Fundamental of Programming

**Student:** Christopher John Picardo (24-1635)

An ASP.NET Core MVC (.NET 10) web application styled with Tailwind CSS, featuring 20 interactive programming examples organized into four core topics. No database is required.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- *(Optional)* [Node.js 22+](https://nodejs.org/) — only needed if rebuilding Tailwind CSS after editing styles (the compiled `wwwroot/css/site.css` is already included).

## How to Start the App

From the repository root:

```powershell
cd .\PICARDOCHRISTOPHERJOHN_24-1635_FUNDAMENTALOFPROGRAMMING
dotnet restore
dotnet build
dotnet run --launch-profile http
```

Open `http://localhost:5291` in your browser (or `https://localhost:7148` with the `https` profile). Press `Ctrl+C` to stop the server.

### Rebuilding Tailwind CSS (optional)

If you modify Razor classes or `Styles/site.css`, rebuild the stylesheet before running:

```powershell
cd .\PICARDOCHRISTOPHERJOHN_24-1635_FUNDAMENTALOFPROGRAMMING
npm install
npm run build:css
```

For live CSS rebuilding during development, run `npm run watch:css` in a second terminal.

## Topics & Routes

The root URL (`/`) redirects to `/basic-io`.

| Topic | Route | Examples (20 total) |
| --- | --- | --- |
| **Basic Input-Output** | `/basic-io` | Basic Calculator, BMI Calculator, Temperature Converter, Personalized Greeting, Circle Area & Circumference |
| **Nested If...Else** | `/nested-if-else` | Number Sign, Grade Checker, Age Group, Largest of Three Numbers, Number Sign & Parity |
| **Loops** | `/loops` | Multiplication Table (`for`), Count 1 to N (`while`), Star Line (`while`), Countdown (`do...while`), Star Triangle (`do...while`) |
| **Arrays** | `/arrays` | 1D Array Sum, 1D Array Largest, 2D Row & Column Totals, 2D Highest & Lowest + Coordinates, 2D Multiplication Table Grid |

## Project Structure

- `PICARDOCHRISTOPHERJOHN_24-1635_FUNDAMENTALOFPROGRAMMING/Controllers/` — Topic controllers (`BasicIO`, `NestedIfElse`, `Loops`, `Arrays`)
- `PICARDOCHRISTOPHERJOHN_24-1635_FUNDAMENTALOFPROGRAMMING/Models/` — Typed form models, validation, and calculation logic grouped by topic
- `PICARDOCHRISTOPHERJOHN_24-1635_FUNDAMENTALOFPROGRAMMING/Views/` — Razor views for each topic and shared layout/error views
- `PICARDOCHRISTOPHERJOHN_24-1635_FUNDAMENTALOFPROGRAMMING/Styles/site.css` — Tailwind CSS source
- `PICARDOCHRISTOPHERJOHN_24-1635_FUNDAMENTALOFPROGRAMMING/wwwroot/css/site.css` — Compiled stylesheet
- `tests/` — Model and web endpoint verification tests

## Running Tests

From the repository root:

```powershell
dotnet run --project .\tests\Examples\Examples.csproj
```

With the web app running, you can also run the endpoint checks from another terminal:

```powershell
.\tests\Test-WebExamples.ps1
```
