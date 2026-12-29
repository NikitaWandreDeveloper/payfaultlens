# PayFaultLens

Payment incident investigation API built with ASP.NET Core 10, Entity Framework Core, SQLite and optional OpenAI integration.

PayFaultLens helps developers and production support teams investigate payment failures, identify probable causes, assess severity and determine appropriate recovery actions.

## Problem Statement

Payment systems encounter failures such as gateway timeouts,
insufficient funds and duplicate transaction requests.

Investigating these incidents manually can increase resolution
time and introduce the risk of incorrect payment retries.

PayFaultLens demonstrates how automated incident analysis
can support consistent troubleshooting decisions.

## Key Features

- RESTful payment incident APIs
- AI-assisted incident analysis integration
- Rule-based fallback mechanism
- Payment failure classification
- Severity-based incident reporting
- Recommended recovery actions
- Asynchronous database operations
- Entity Framework Core migrations
- Automated demo data seeding
- Dependency injection
- Cancellation token support

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend development |
| ASP.NET Core 10 | REST API development |
| Entity Framework Core 10 | Data access |
| SQLite | Database |
| OpenAI Responses API | Optional AI analysis |
| IHttpClientFactory | External API communication |
| GitHub Codespaces | Development environment |
| Git | Version control |

## Architecture

| Component | Responsibility |
|---|---|
| API Layer | Handles HTTP requests and responses |
| Service Layer | Retrieves payment incidents |
| Data Access Layer | Manages database operations using EF Core |
| SQLite Database | Stores payment incident records |
| AI Analysis Controller | Coordinates incident analysis |
| OpenAI Integration | Requests AI-assisted root cause analysis |
| Rule-Based Fallback | Provides deterministic analysis when AI is unavailable |

### Application Workflow

1. Receive payment incident analysis request.
2. Retrieve transaction details from SQLite.
3. Validate transaction availability.
4. Check AI service configuration.
5. Request AI-assisted analysis when configured.
6. Apply rule-based fallback for missing credentials or unsuccessful provider HTTP responses.
7. Return analysis and recommended recovery actions.


## Supported Payment Scenarios

| Transaction ID | Error Code | Severity | Recommended Action |
|---|---|---|---|
| TXN1001 | GATEWAY_TIMEOUT | High | Verify payment status before retrying |
| TXN1002 | INSUFFICIENT_FUNDS | Medium | Request an alternative payment method |
| TXN1003 | DUPLICATE_REQUEST | High | Retrieve the original transaction result |

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/payment-incidents` | Retrieve payment incidents |
| POST | `/api/payment-incidents/{transactionId}/analyze` | Analyze a payment incident |

The analysis endpoint is currently enabled in the Development environment.

## Sample Request

```http
POST /api/payment-incidents/TXN1001/analyze
```

## Sample Response

```json
{
  "transactionId": "TXN1001",
  "errorCode": "GATEWAY_TIMEOUT",
  "severity": "High",
  "analysisSource": "RuleBased",
  "analysis": "Gateway timeout. Verify transaction status before retrying.",
  "recommendedAction": "Verify payment status before retrying."
}
```

## AI Integration and Fallback Strategy

PayFaultLens supports two analysis paths.

### AI-Assisted Analysis

The application integrates with the OpenAI Responses API
to request incident analysis based on payment gateway,
transaction status and error code.

The analysis request covers:

- Probable root cause
- Incident severity
- Recommended recovery action
- Retry safety

### Rule-Based Analysis

When the API key is unavailable or the AI provider returns
an unsuccessful HTTP status, the application uses predefined
rules to generate an incident analysis.

This allows the demo to operate without external AI credits.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git
- OpenAI API key (optional)

### Clone the Repository

```bash
git clone https://github.com/NikitaWandreDeveloper/payfaultlens.git
cd payfaultlens
```

### Restore Dependencies

```bash
dotnet restore PayFaultLens.API
dotnet tool restore
```

### Initialize the Database

```bash
dotnet ef database update --project PayFaultLens.API
```

### Run the Application

```bash
dotnet run --project PayFaultLens.API --no-launch-profile -- --environment Development --urls http://localhost:5001
```

Demo incidents are automatically inserted when the incident
table is empty in the Development environment.

### Retrieve Payment Incidents

```bash
curl http://localhost:5001/api/payment-incidents
```

### Analyze a Payment Incident

```bash
curl -X POST http://localhost:5001/api/payment-incidents/TXN1001/analyze
```

## Security and Configuration

- API credentials are read from the `OPENAI_API_KEY` environment variable.
- API keys should never be committed to source control.
- The analysis endpoint is restricted to the Development environment.
- The demo uses synthetic payment incidents.
- Only gateway name, payment status and error code are included in the AI request.

## Manual Testing Results

| Test Scenario | Result |
|---|---|
| Database connectivity | Passed |
| EF Core migrations | Passed |
| Demo data seeding | Passed |
| Payment incident retrieval | Passed |
| Gateway timeout fallback | Passed |
| Insufficient funds fallback | Passed |
| Duplicate request fallback | Passed |
| Invalid transaction ID | Passed — HTTP 404 |
| Successful live AI analysis | Pending verification |

## Engineering Concepts Demonstrated

- Dependency Injection
- Interface-based service abstraction
- Asynchronous programming
- RESTful API design
- Database migrations
- External API integration
- Graceful degradation
- Payment retry safety
- Environment-based configuration

## Roadmap

- [ ] React dashboard
- [ ] Automated unit and integration tests
- [ ] Live AI response validation
- [ ] Structured AI response handling
- [ ] Global exception handling
- [ ] Structured logging and monitoring
- [ ] Circuit breaker and timeout handling
- [ ] Authentication and authorization
- [ ] Docker containerization
- [ ] CI/CD using GitHub Actions

## Author

**Nikita Wandre**

Software Engineer | .NET Backend Development | Payment Systems

[GitHub Profile](https://github.com/NikitaWandreDeveloper)
