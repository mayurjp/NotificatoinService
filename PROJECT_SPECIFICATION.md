# PROJECT_SPECIFICATION.md

> **Repository Name:** NotificationService
> **Project Type:** .NET 9 Worker Service
> **Architecture:** Clean Architecture
> **Message Broker:** RabbitMQ
> **Database:** SQL Server Express / SQL Server LocalDB
> **ORM:** Entity Framework Core
> **Target Framework:** .NET 9
> **Language:** C# 13

---

# 1. Executive Summary

## Purpose

The purpose of this repository is to build a **production-style notification processing system** using modern .NET development practices.

The application consumes notification messages from RabbitMQ and dispatches them through multiple channels: **Email**, **SMS**, and **Push Notification**. Every dispatch is tracked with retry attempts using exponential backoff. Notifications that exhaust all retries are moved to a **dead-letter queue** for inspection and manual intervention.

The project should demonstrate enterprise software engineering principles rather than solving every possible business problem.

The completed solution should be suitable as a professional GitHub portfolio project.

---

## Primary Objectives

- Demonstrate .NET Worker Services
- Demonstrate Clean Architecture
- Demonstrate RabbitMQ integration
- Demonstrate Dependency Injection
- Demonstrate Entity Framework Core
- Demonstrate SQL Server integration
- Demonstrate retry with exponential backoff
- Demonstrate dead-letter queue pattern
- Demonstrate channel-based dispatch abstraction
- Demonstrate structured logging
- Demonstrate unit testing
- Demonstrate production-ready coding practices

---

## Success Criteria

A developer should be able to:

- Clone the repository
- Start Docker Compose (RabbitMQ + SQL Server)
- Run EF Core migrations
- Start the Worker Service
- Publish notification messages to RabbitMQ
- Observe dispatch through Email, SMS, and Push channels
- Observe retries with exponential backoff on failure
- Observe dead-letter queue when retries are exhausted
- Review notification history in SQL Server
- Review structured logs
- Execute all unit tests successfully

---

# 2. Business Problem

Modern applications need to send notifications to users through multiple channels. These notifications must be:

- **Reliable** — no notification should be silently lost
- **Resilient** — temporary provider failures should not cause permanent loss
- **Observable** — every delivery attempt should be traceable
- **Scalable** — channels should be independently scalable

External providers (SMTP servers, SMS gateways, push notification services) experience transient failures. A simple fire-and-forget approach leads to lost notifications and frustrated users.

A robust notification service requires:

1. Reliable message queuing to decouple producers from consumers.
2. Multi-channel dispatch with provider abstraction.
3. Retry with exponential backoff for transient failures.
4. Dead-letter queue for notifications that consistently fail.
5. Full audit trail of every delivery attempt.
6. Graceful shutdown to avoid in-flight message loss.

This repository implements all of the above.

---

# 3. Project Goals

## Functional Goals

The application shall:

- Consume notification messages from RabbitMQ.
- Route messages to the correct channel (Email, SMS, Push).
- Simulate dispatch to each channel provider.
- Retry failed dispatches with exponential backoff.
- Move exhausted notifications to a dead-letter queue.
- Persist every notification and attempt to SQL Server.
- Provide structured logs for every operation.

---

## Technical Goals

The repository shall demonstrate:

- Clean Architecture
- SOLID Principles
- Repository Pattern
- Dependency Injection
- Entity Framework Core
- SQL Server Express / LocalDB
- RabbitMQ integration
- Background Workers
- Generic Host
- Retry policies
- Exponential backoff
- Dead-letter queue pattern
- Serilog
- xUnit
- Moq
- FluentAssertions
- GitHub Actions

---

## Engineering Goals

The project should be:

- Maintainable
- Testable
- Readable
- Extensible (adding new channels requires minimal change)
- Well documented
- Production-inspired

---

# 4. Learning Objectives

A developer completing this repository should understand:

- Worker Services
- BackgroundService
- Generic Host
- RabbitMQ basics (exchanges, queues, bindings, consumers)
- Retry policies
- Exponential backoff calculation
- Dead-letter queue pattern
- Clean Architecture
- EF Core with SQL Server
- Repository pattern
- Channel abstraction (strategy pattern)
- Dependency Injection
- Configuration
- Logging
- Unit Testing
- Docker Compose multi-container setup

---

# 5. Project Scope

## In Scope

The repository includes:

- Worker Service consuming from RabbitMQ
- Email channel dispatcher (simulated)
- SMS channel dispatcher (simulated)
- Push Notification channel dispatcher (simulated)
- Retry policy service (shared, exponential backoff)
- Dead-letter queue service
- SQL Server persistence for notifications and attempts
- EF Core Migrations
- Configuration-driven behavior
- Structured logging
- Unit tests
- Docker Compose (RabbitMQ + SQL Server + Worker)
- GitHub Actions CI

---

## Out of Scope

The repository intentionally excludes:

- REST APIs
- MVC / Razor Pages
- Authentication / Authorization
- Real SMS provider (Twilio, etc.)
- Real email provider (SendGrid, etc.)
- Real push provider (Firebase, etc.)
- Kubernetes
- Distributed tracing
- Real-time dashboards
- Multi-tenant support
- Notification templates
- Scheduled notifications
- Rate limiting

These topics belong to future repositories.

---

# 6. Target Audience

This repository is designed for:

- Recruiters
- Hiring managers
- Senior .NET developers
- Students learning backend development
- Developers learning Clean Architecture
- Developers learning Worker Services
- Developers learning RabbitMQ integration

Readability should always be prioritized over unnecessary optimization.

---

# 7. High-Level Business Workflow

```text
Application Starts
        │
        ▼
Load Configuration
        │
        ▼
Apply EF Core Migrations
        │
        ▼
Connect to RabbitMQ
        │
        ▼
Start Worker Service
        │
        ▼
Consume Message from Queue
        │
        ▼
Deserialize Notification
        │
        ▼
Persist to SQL Server (PENDING)
        │
        ▼
Route to Channel Dispatcher
        │
 ┌──────┼──────────┬──────────┐
 ▼      ▼          ▼          ▼
Email   SMS       Push    (Future)
 │      │          │
 └──────┼──────────┘
        ▼
   Dispatch Attempt
        │
    ┌───┴───────────┐
    ▼               ▼
Success          Failure
    │               │
    ▼               ▼
Mark DELIVERED  Increment RetryCount
    │               │
    ▼           ┌───┴───────────┐
Write Logs     ▼               ▼
            Retries < Max   Retries >= Max
                │               │
                ▼               ▼
         Exponential          Move to
           Backoff         Dead-Letter
           Delay              Queue
                │               │
                ▼               ▼
         Re-publish         Mark FAILED
         to Queue           Write Logs
```

---

# 8. Business Rules

The following business rules are mandatory.

## BR-001 — Channel Routing

Each notification must specify exactly one channel: `Email`, `SMS`, or `Push`.

Unknown channels must be rejected immediately and moved to the dead-letter queue.

---

## BR-002 — Idempotency

A notification with the same unique identifier must not be processed more than once.

If a notification is already persisted with status `Delivered`, subsequent deliveries of the same ID must be discarded.

---

## BR-003 — Retry Policy

Failed dispatches must be retried using exponential backoff.

Default retry configuration:
- **Max attempts:** 3
- **Base delay:** 1 second
- **Backoff multiplier:** 2
- **Delay formula:** `BaseDelay × (Multiplier ^ (AttemptNumber - 1))`

Example delays: 1s → 2s → 4s

---

## BR-004 — Dead-Letter Queue

Notifications that exhaust all retry attempts must be moved to the dead-letter queue.

The dead-letter entry must include:
- Original notification contents
- All attempt results
- Final error message
- Timestamp of dead-lettering

---

## BR-005 — Persistent State

Every notification must be persisted to SQL Server with its current status.

Allowed statuses: `Pending`, `Processing`, `Delivered`, `Failed`.

Every dispatch attempt must be persisted as a child record with:
- Attempt timestamp
- Success or failure
- Error message (if failed)
- Duration

---

## BR-006 — Graceful Consumer Acknowledgment

Messages must be acknowledged (ACK) in RabbitMQ only after successful persistence.

Messages must be negatively acknowledged (NACK) on failure to allow requeue.

---

## BR-007 — Channel Simulation

Email, SMS, and Push dispatchers must simulate delivery (no real providers).

Each simulated dispatcher must:
- Log the notification content
- Introduce a configurable random failure rate
- Simulate realistic processing delay

---

## BR-008 — Observability

Every significant operation shall be logged with structured data:
- Notification ID
- Channel
- Attempt number
- Result
- Duration
- Error details (if any)

---

## BR-009 — Recoverable Failures

Transient failures (RabbitMQ disconnect, SQL timeout) shall not stop the Worker Service.

The worker must reconnect and resume processing.

---

# 9. Functional Requirements

## Message Consumption

The application shall:

- Connect to RabbitMQ on startup.
- Declare exchanges and queues (configurable).
- Bind queues with routing keys per channel.
- Consume messages asynchronously.
- Handle connection drops gracefully.
- Acknowledge messages after successful processing.
- Prefetch a configurable number of messages.

---

## Channel Dispatch

The application shall dispatch through:

### Email Channel
- Accept recipient address, subject, and body.
- Validate email format.
- Simulate SMTP delivery.
- Log simulated send result.

### SMS Channel
- Accept phone number and message body.
- Validate phone format.
- Simulate SMS gateway delivery.
- Log simulated send result.

### Push Notification Channel
- Accept device token, title, and body.
- Simulate push notification delivery.
- Log simulated send result.

---

## Retry with Exponential Backoff

The application shall:

- Catch dispatch failures per channel.
- Calculate backoff delay using exponential formula.
- Republish the notification to a delay-aware queue or sleep before retry.
- Increment the attempt counter.
- Persist each attempt result.
- Stop retrying when max attempts are reached.

---

## Dead-Letter Queue

The application shall:

- Detect notifications that have exhausted retries.
- Create a dead-letter record in SQL Server.
- Publish the notification to a dedicated DLQ exchange in RabbitMQ.
- Log the dead-letter event with full context.

---

## Persistence

The application shall:

- Persist every notification on first receipt.
- Update notification status on each state change.
- Persist every dispatch attempt.
- Provide repository abstractions for all database operations.
- Use EF Core with SQL Server provider.

---

## Logging

The application shall log:

- Worker startup
- Worker shutdown
- RabbitMQ connection events
- Message consumption
- Channel dispatch attempts
- Retry events
- Dead-letter events
- Database operations
- Unexpected exceptions

---

# 10. Non-Functional Requirements

## Reliability

The Worker Service must recover from:
- RabbitMQ disconnections
- SQL Server transient failures
- Provider simulation errors

Without losing in-flight notifications.

---

## Maintainability

Every class should have a single responsibility.

Channel dispatchers must implement a common interface for easy addition of new channels.

---

## Extensibility

Adding a new notification channel (e.g., Webhook, Slack, Teams) should require:
1. A new class implementing `IChannelDispatcher`.
2. Registration in the DI container.
3. Configuration entry.
4. No changes to existing code.

---

## Testability

Business logic must not depend on infrastructure.

All services must be unit testable via constructor-injected interfaces.

---

## Performance

Expected throughput:
- **100–10,000 notifications/day**
- Single consumer instance

The project prioritizes correctness and maintainability over throughput optimization.

---

## Security

The application shall:
- Never log sensitive recipient data at Information level.
- Treat all incoming message content as untrusted.
- Validate all input fields.
- Avoid exposing connection strings in logs.

---

## Configuration

No hardcoded values.

All configurable settings must reside in `appsettings.json`:
- RabbitMQ connection string
- Queue and exchange names
- Retry policy parameters
- Channel failure simulation rates
- Logging levels

---

## Logging

Structured logging shall be used throughout the application.

`Console.WriteLine()` must not be used within business logic.

---

# 11. Technology Stack

## Language
- C# 13

## Framework
- .NET 9 Worker Service

## Message Broker
- RabbitMQ
- RabbitMQ.Client library

## Database
- SQL Server Express
- SQL Server LocalDB

## ORM
- Entity Framework Core
- SQL Server Provider
- EF Core Migrations

## Logging
- Serilog

## Testing
- xUnit
- Moq
- FluentAssertions

## Configuration
- Microsoft.Extensions.Configuration
- Options Pattern

## Dependency Injection
- Microsoft.Extensions.DependencyInjection

## Hosting
- Generic Host
- Hosted Services (BackgroundService)

## Build System
- MSBuild

## Continuous Integration
- GitHub Actions

## Containerization
- Docker
- Docker Compose

---

# 12. Design Principles

## SOLID

- **S**ingle Responsibility — each class has one reason to change.
- **O**pen/Closed — new channels extend without modifying existing code.
- **L**iskov Substitution — channel implementations are interchangeable.
- **I**nterface Segregation — small, focused interfaces.
- **D**ependency Inversion — depend on abstractions, not implementations.

---

## Clean Architecture

- Domain depends on nothing.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- Worker depends on Application and Infrastructure.

Business rules never depend on infrastructure.

---

## Separation of Concerns

- Channel dispatchers should not manage retries.
- Retry policy should not know about RabbitMQ.
- RabbitMQ consumers should not contain dispatch logic.
- Repositories should not validate notifications.
- Each responsibility belongs in exactly one place.

---

## Fail Fast

Invalid notifications should be rejected on deserialization with meaningful log messages.

---

## Explicit Dependencies

Every dependency must be visible through constructor injection.

The application shall not use:
- Service Locator pattern
- Static service access
- Hidden dependencies

---

## Coding Standards

- Nullable Reference Types enabled.
- Implicit Usings enabled.
- Async-first programming model.
- One public type per file.
- Consistent naming conventions.
- No magic strings.
- Configuration-driven behavior.
- Structured logging throughout.
- Unit tests for business logic.

---

# 13. Clean Architecture

## Architectural Style

The solution shall follow **Clean Architecture**.

```text
              Worker (Host)
                  │
                  ▼
            Application
                  │
                  ▼
               Domain
                  ▲
                  │
           Infrastructure
```

---

## Dependency Rules

### Domain Project

May depend on:
- .NET Base Class Library only

Must NOT depend on:
- EF Core, SQL Server, RabbitMQ, Serilog, Configuration, any other project

### Application Project

May depend on:
- Domain

Must NOT depend on:
- EF Core, RabbitMQ, File System, Worker

Contains business use cases, interfaces, DTOs, and service implementations.

### Infrastructure Project

May depend on:
- Domain
- Application

Contains all external integrations: RabbitMQ, EF Core, simulated providers.

### Worker Project

Depends on:
- Application
- Infrastructure

Contains only startup, configuration, and hosted workers.

No business logic allowed here.

---

# 14. Solution Structure

```text
NotificationService.sln

src/
    NotificationService.Domain/
    NotificationService.Application/
    NotificationService.Infrastructure/
    NotificationService.Worker/

tests/
    NotificationService.Tests/

docs/
    architecture/
    sequences/

database/

.github/
    workflows/

docker-compose.yml
Dockerfile
README.md
PROJECT_SPECIFICATION.md
```

---

# 15. Project Responsibilities

## Domain Project

### Purpose
Core business model. Technology-independent.

### Folder Structure

```text
Domain/
    Entities/
        Notification.cs
        NotificationAttempt.cs
        DeadLetter.cs
    Enums/
        NotificationChannel.cs
        NotificationStatus.cs
        DeliveryResult.cs
    ValueObjects/
        EmailAddress.cs
        PhoneNumber.cs
        DeviceToken.cs
    Abstractions/
        IClock.cs
    Exceptions/
        NotificationDomainException.cs
        InvalidChannelException.cs
    Constants/
        NotificationConstants.cs
```

### Entity: Notification

```text
Id (Guid)
ExternalId (string) — idempotency key
Channel (NotificationChannel) — Email, SMS, Push
Recipient (string)
Subject (string, optional)
Body (string)
Status (NotificationStatus) — Pending, Processing, Delivered, Failed
RetryCount (int)
MaxRetries (int)
CreatedAtUtc (DateTime)
UpdatedAtUtc (DateTime)
Attempts (ICollection<NotificationAttempt>)
```

### Entity: NotificationAttempt

```text
Id (Guid)
NotificationId (Guid)
AttemptNumber (int)
Result (DeliveryResult) — Success, Failure
ErrorMessage (string, optional)
DurationMs (long)
AttemptedAtUtc (DateTime)
```

### Entity: DeadLetter

```text
Id (Guid)
NotificationId (Guid)
OriginalChannel (NotificationChannel)
OriginalRecipient (string)
OriginalBody (string)
FinalError (string)
TotalAttempts (int)
DeadLetteredAtUtc (DateTime)
```

### Enumerations

**NotificationChannel:** `Email`, `SMS`, `Push`

**NotificationStatus:** `Pending`, `Processing`, `Delivered`, `Failed`

**DeliveryResult:** `Success`, `Failure`

---

## Application Project

### Purpose
Business use cases and orchestration. No infrastructure dependencies.

### Folder Structure

```text
Application/
    Abstractions/
        INotificationRepository.cs
        IDeadLetterRepository.cs
        IChannelDispatcher.cs
        IRetryPolicyService.cs
        IDeadLetterService.cs
        IRabbitMqConsumer.cs
    DTOs/
        NotificationMessage.cs
        DispatchResult.cs
        RetryContext.cs
    Services/
        NotificationOrchestrator.cs
        RetryPolicyService.cs
        DeadLetterService.cs
    Interfaces/
        (shared with Abstractions)
    Mapping/
        NotificationMapper.cs
    Validators/
        NotificationValidator.cs
```

### Service: NotificationOrchestrator

The central coordinator. Responsibilities:

- Receive deserialized notification.
- Validate notification.
- Persist initial state.
- Route to correct channel dispatcher.
- Invoke retry policy on failure.
- Invoke dead-letter service when retries exhausted.
- Update notification status.

### Service: RetryPolicyService

Shared retry logic.

- Calculate exponential backoff delay.
- Determine if retry should be attempted.
- Configurable via options.

### Service: DeadLetterService

- Create dead-letter record.
- Publish to DLQ exchange.
- Log dead-letter event.

### Key Interfaces

```csharp
public interface IChannelDispatcher
{
    NotificationChannel Channel { get; }
    Task<DispatchResult> DispatchAsync(
        Notification notification,
        CancellationToken cancellationToken);
}

public interface INotificationRepository
{
    Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Notification notification, CancellationToken ct);
    Task UpdateAsync(Notification notification, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

public interface IDeadLetterRepository
{
    Task AddAsync(DeadLetter deadLetter, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

public interface IRetryPolicyService
{
    bool ShouldRetry(int currentRetryCount, int maxRetries);
    TimeSpan CalculateBackoffDelay(int retryCount);
}
```

---

## Infrastructure Project

### Purpose
All external integrations and implementations.

### Folder Structure

```text
Infrastructure/
    Persistence/
        NotificationDbContext.cs
        Migrations/
        Configurations/
            NotificationConfiguration.cs
            NotificationAttemptConfiguration.cs
            DeadLetterConfiguration.cs
    Repositories/
        NotificationRepository.cs
        DeadLetterRepository.cs
    Messaging/
        RabbitMqConnectionManager.cs
        RabbitMqConsumer.cs
        RabbitMqPublisher.cs
    Dispatchers/
        EmailDispatcher.cs
        SmsDispatcher.cs
        PushNotificationDispatcher.cs
    Services/
        ExponentialBackoffCalculator.cs
    DependencyInjection/
        InfrastructureServiceRegistration.cs
    Options/
        RetryOptions.cs
        RabbitMqOptions.cs
        ChannelOptions.cs
    Logging/
        LoggerExtensions.cs
```

### EF Core DbContext

```csharp
public class NotificationDbContext : DbContext
{
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<NotificationAttempt> NotificationAttempts { get; set; }
    public DbSet<DeadLetter> DeadLetters { get; set; }
}
```

### Simulated Dispatchers

Each dispatcher:

- Logs the notification content with channel-specific formatting.
- Introduces a short simulated delay (e.g., 100–500ms).
- Has a configurable random failure rate (e.g., 20%).
- Returns a `DispatchResult` indicating success or failure.

```csharp
public class EmailDispatcher : IChannelDispatcher
{
    public NotificationChannel Channel => NotificationChannel.Email;

    public async Task<DispatchResult> DispatchAsync(
        Notification notification,
        CancellationToken cancellationToken)
    {
        // Simulate SMTP delivery
        // Random failure based on configured rate
        // Log structured output
    }
}
```

---

## Worker Project

### Purpose
Application entry point. Host configuration and startup only.

### Files

```text
Worker/
    Program.cs
    NotificationConsumerWorker.cs
    appsettings.json
    appsettings.Development.json
```

### Program.cs Responsibilities

- Create Host Builder.
- Configure services (DI registration).
- Configure Serilog.
- Configure RabbitMQ connection.
- Run EF Core migrations on startup.

### NotificationConsumerWorker.cs

A `BackgroundService` that:

1. Connects to RabbitMQ on start.
2. Declares exchanges and queues.
3. Starts consuming messages.
4. Deserializes each message into a `NotificationMessage`.
5. Delegates processing to `NotificationOrchestrator`.
6. Acknowledges or rejects messages.
7. Handles reconnection on connection failure.
8. Gracefully stops on shutdown signal.

---

# 16. Configuration Schema

### appsettings.json

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" }
    ]
  },
  "ConnectionStrings": {
    "NotificationDb": "Server=localhost;Database=NotificationDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "RabbitMq": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest",
    "VirtualHost": "/",
    "ExchangeName": "notifications.exchange",
    "QueueName": "notifications.queue",
    "DeadLetterExchangeName": "notifications.dlx",
    "DeadLetterQueueName": "notifications.dlq",
    "PrefetchCount": 10
  },
  "Retry": {
    "MaxAttempts": 3,
    "BaseDelaySeconds": 1,
    "BackoffMultiplier": 2
  },
  "Channels": {
    "Email": {
      "Enabled": true,
      "SimulatedFailureRate": 0.2,
      "SimulatedDelayMs": 200
    },
    "Sms": {
      "Enabled": true,
      "SimulatedFailureRate": 0.15,
      "SimulatedDelayMs": 150
    },
    "Push": {
      "Enabled": true,
      "SimulatedFailureRate": 0.25,
      "SimulatedDelayMs": 300
    }
  }
}
```

---

# 17. Docker Compose

```yaml
version: "3.8"

services:
  rabbitmq:
    image: rabbitmq:3-management
    container_name: notification-rabbitmq
    ports:
      - "5672:5672"
      - "15672:15672"
    environment:
      RABBITMQ_DEFAULT_USER: guest
      RABBITMQ_DEFAULT_PASS: guest
    healthcheck:
      test: ["CMD", "rabbitmq-diagnostics", "ping"]
      interval: 10s
      timeout: 5s
      retries: 5

  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: notification-sqlserver
    environment:
      SA_PASSWORD: "YourPassword123!"
      ACCEPT_EULA: "Y"
    ports:
      - "1433:1433"
    healthcheck:
      test: ["CMD-SHELL", "/opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourPassword123! -Q 'SELECT 1'"]
      interval: 10s
      timeout: 5s
      retries: 5

  worker:
    build:
      context: .
      dockerfile: Dockerfile
    container_name: notification-worker
    depends_on:
      rabbitmq:
        condition: service_healthy
      sqlserver:
        condition: service_healthy
    environment:
      ConnectionStrings__NotificationDb: "Server=sqlserver;Database=NotificationDb;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True;"
      RabbitMq__HostName: "rabbitmq"
```

---

# 18. Testing Strategy

## Unit Tests

### Domain Tests

- Entity creation and state transitions.
- Value object validation (EmailAddress, PhoneNumber).
- Enumeration behavior.
- Domain exception throwing.

### Application Tests

- `NotificationOrchestrator` with mocked dependencies.
- `RetryPolicyService` backoff calculation.
- `DeadLetterService` with mocked repository.
- `NotificationValidator` for valid/invalid inputs.

### Infrastructure Tests

- `EmailDispatcher`, `SmsDispatcher`, `PushNotificationDispatcher` simulated behavior.
- `ExponentialBackoffCalculator` correctness.
- Repository methods with in-memory EF Core provider.

## Test Data

Use builders or fixture helpers to create:
- Valid notifications for each channel.
- Notifications with various retry counts.
- Dead-letter entries.

## Mocking Strategy

- `INotificationRepository` — Moq
- `IDeadLetterRepository` — Moq
- `IChannelDispatcher` — Moq
- `IRabbitMqConsumer` — Moq (use in orchestration tests)

---

# 19. GitHub Actions CI

```yaml
name: Build and Test

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: ubuntu-latest

    services:
      rabbitmq:
        image: rabbitmq:3-management
        ports:
          - 5672:5672
        env:
          RABBITMQ_DEFAULT_USER: guest
          RABBITMQ_DEFAULT_PASS: guest

    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: "9.0.x"

      - name: Restore dependencies
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore --configuration Release

      - name: Test
        run: dotnet test --no-build --configuration Release --verbosity normal
```

---

# 20. Sequence Diagrams

## Happy Path — Successful Email Dispatch

```text
Producer          RabbitMQ         Worker           Orchestrator       Dispatcher        SQL Server
   │                 │               │                   │                  │                 │
   ├─Publish──►      │               │                   │                  │                 │
   │                 ├─Deliver──►    │                   │                  │                 │
   │                 │               ├─Deserialize──►    │                  │                 │
   │                 │               │                   ├─Persist(New)─────────────────────► │
   │                 │               │                   │                  │                 │
   │                 │               │                   ├─Dispatch───────► │                 │
   │                 │               │                   │                  ├─Simulate──────► │
   │                 │               │                   │                  │ (log)           │
   │                 │               │                   │◄─Success─────────┤                 │
   │                 │               │                   ├─PersistAttempt───────────────────► │
   │                 │               │                   ├─UpdateStatus(Delivered)───────────► │
   │                 │               │◄──ACK─────────────┤                  │                 │
```

## Retry with Exponential Backoff

```text
Worker           Orchestrator       RetryPolicy       Dispatcher        RabbitMQ
   │                  │                  │                 │                 │
   ├─Deserialize──►   │                  │                 │                 │
   │                  ├─Dispatch────────►│                 │                 │
   │                  │                  ├─Dispatch───────►│                 │
   │                  │                  │◄────Failure─────┤                 │
   │                  │                  ├─CalcBackoff()   │                 │
   │                  │                  ├─RetryCount < Max│                 │
   │                  │                  ├─Sleep(2s)       │                 │
   │                  │                  ├─Dispatch───────►│                 │
   │                  │                  │◄────Success─────┤                 │
   │                  │◄──OK─────────────┤                 │                 │
   │◄──ACK───────────┤                  │                 │                 │
```

## Exhausted Retries → Dead-Letter Queue

```text
Worker           Orchestrator       RetryPolicy       Dispatcher        SQL Server       RabbitMQ
   │                  │                  │                 │                 │                 │
   │                  ├─Dispatch────────►│                 │                 │                 │
   │                  │                  ├─Dispatch───────►│                 │                 │
   │                  │                  │◄────Failure─────┤                 │                 │
   │                  │                  ├─RetryCount >= Max                 │                 │
   │                  │◄──Exhausted──────┤                 │                 │                 │
   │                  ├─PersistDeadLetter───────────────────────────────────►                 │
   │                  ├─UpdateStatus(Failed)────────────────────────────────►                 │
   │                  ├─Publish(DLQ)────────────────────────────────────────────────────────► │
   │                  │◄──OK──────────────────────────────────────────────┤                 │
   │◄──ACK───────────┤                  │                 │                 │                 │
```

---

# 21. Error Handling Philosophy

## Expected Failures

- Invalid notification payload (bad JSON)
- Unknown channel type
- Validation failure (missing required fields)
- Simulated provider failure

Handled gracefully. Retried or dead-lettered as appropriate. Worker continues.

## Unexpected Failures

- RabbitMQ connection lost
- SQL Server unavailable
- Configuration corruption

Logged with full context. Worker attempts reconnection automatically.

## Exception Logging

Every exception log must include:
- Notification ID (if available)
- Channel
- Attempt number
- Exception message
- Stack trace (Error level only)
- Timestamp

---

# 22. Future Improvements

1. **Real Providers** — integrate SendGrid/Twilio/Firebase behind the same `IChannelDispatcher` interface.
2. **Webhook Channel** — generic HTTP POST dispatcher for webhook-based notifications.
3. **Priority Queues** — high-priority notifications skip the queue.
4. **Scheduled Notifications** — delay delivery to a specific time.
5. **Rate Limiting** — respect provider rate limits.
6. **Delivery Analytics** — dashboard showing delivery rates, channel breakdown, failure trends.
7. **Health Checks** — `/health` endpoint exposing RabbitMQ and SQL connectivity.
8. **OpenTelemetry** — distributed tracing across the pipeline.
9. **Notification Templates** — Razor-based templates for email/SMS/push body.
10. **Multi-tenancy** — isolate notifications by tenant.

---

# 23. Definition of Ready

Development may begin once:

- Solution structure is finalized.
- Domain model is approved.
- EF Core entity configurations are finalized.
- Configuration schema is documented.
- Interface contracts are defined.
- Docker Compose is validated.

---

**End of Specification**
