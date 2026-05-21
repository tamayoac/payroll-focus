# Coffee Machine API

A .NET Core Web API simulating an internet-connected coffee machine.

## Prerequisites

- .NET 9 SDK

## How to Run

```bash
cd CoffeeMachine.Api
dotnet run
```

## How to Test

```bash
dotnet test
```

## Project Layout

- `CoffeeMachine.Api/` — the API itself
  - `Controllers/` — HTTP layer (thin, delegates to services)
  - `Services/` — business logic and counter
  - `Models/` — response DTO
- `CoffeeMachine.Tests/` — integration tests (WebApplicationFactory) and unit tests
- `sql-answers/` — SQL technical test responses

## Endpoint

`GET /brew-coffee`

Returns a JSON body with a message and ISO-8601 timestamp.  
Every 5th request returns `503`. On April 1st, returns `418`.

## Branches

| Branch | Description |
|--------|-------------|
| `main` | Core requirements |
| `feature/weather-service-integration` | Extra credit — checks weather API, serves iced coffee when > 30°C |
