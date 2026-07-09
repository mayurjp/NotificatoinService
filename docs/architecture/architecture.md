# Architecture

## Clean Architecture Overview

```mermaid
graph TB
    subgraph "Worker Layer"
        W[Worker Service<br/>Program.cs + ConsumerWorker]
    end

    subgraph "Infrastructure Layer"
        EF[EF Core<br/>NotificationsDbContext]
        RBMQ[RabbitMQ<br/>Consumer + Publisher]
        DISP[Channel Dispatchers<br/>Email | SMS | Push]
        REPO[Repositories<br/>Notification | DeadLetter]
    end

    subgraph "Application Layer"
        ORCH[NotificationOrchestrator]
        RETRY[RetryPolicyService]
        DLQ[DeadLetterService]
        VLDR[NotificationValidator]
        MAPR[NotificationMapper]
    end

    subgraph "Domain Layer"
        N[Notification Entity]
        NA[NotificationAttempt Entity]
        DL[DeadLetter Entity]
        VO[Value Objects<br/>EmailAddress | PhoneNumber]
        EN[Enums<br/>Channel | Status | Result]
    end

    W --> ORCH
    W --> RBMQ
    ORCH --> RETRY
    ORCH --> DLQ
    ORCH --> VLDR
    ORCH --> MAPR
    ORCH --> DISP
    ORCH --> REPO
    RETRY --> N
    DLQ --> DL
    DLQ --> REPO
    REPO --> EF
    DISP --> N
    MAPR --> EN
    VLDR --> EN
```

## Dependency Direction

```
┌──────────────────────────────────────────┐
│                  Worker                  │ ← Host, DI, Startup
├──────────────────────────────────────────┤
│             Infrastructure               │ ← EF Core, RabbitMQ, Simulated Providers
├──────────────────────────────────────────┤
│              Application                 │ ← Orchestrator, Retry, DTOs, Interfaces
├──────────────────────────────────────────┤
│                Domain                    │ ← Entities, Enums, Value Objects
└──────────────────────────────────────────┘
```

**Rule**: Dependencies always point downward. Higher layers can reference lower layers. Lower layers never reference higher layers.

## Solution Structure

```
NotificationService.sln
│
├── src/
│   ├── NotificationService.Domain/          (10 files)
│   │   ├── Entities/         Notification, NotificationAttempt, DeadLetter
│   │   ├── Enums/            NotificationChannel, NotificationStatus, DeliveryResult
│   │   ├── ValueObjects/     EmailAddress, PhoneNumber
│   │   ├── Abstractions/     IClock
│   │   └── Exceptions/       NotificationDomainException, InvalidChannelException
│   │
│   ├── NotificationService.Application/     (10 files)
│   │   ├── Abstractions/     IChannelDispatcher, IRetryPolicyService, INotificationRepository
│   │   │                     IDeadLetterRepository, IDeadLetterService, IRabbitMqPublisher
│   │   ├── DTOs/             NotificationMessage, DispatchResult, RetryContext
│   │   ├── Services/         NotificationOrchestrator, RetryPolicyService, DeadLetterService
│   │   ├── Validators/       NotificationValidator
│   │   └── Mapping/          NotificationMapper
│   │
│   ├── NotificationService.Infrastructure/  (13 files)
│   │   ├── Persistence/      NotificationDbContext, Configurations/
│   │   ├── Repositories/     NotificationRepository, DeadLetterRepository
│   │   ├── Messaging/        RabbitMqConsumer
│   │   ├── Dispatchers/      SimulatedDispatcher, EmailDispatcher, SmsDispatcher
│   │   │                     PushNotificationDispatcher
│   │   ├── Services/         SystemClock
│   │   ├── DependencyInjection/  InfrastructureServiceRegistration
│   │   └── Options/          RabbitMqOptions, ChannelOptions
│   │
│   └── NotificationService.Worker/           (3 files)
│       ├── Program.cs
│       ├── NotificationConsumerWorker.cs
│       └── appsettings.json
│
├── tests/
│   └── NotificationService.Tests/            (13 files)
│       ├── Domain/     NotificationTests, NotificationAttemptTests, DeadLetterTests
│       │               EmailAddressTests, PhoneNumberTests
│       ├── Application/  RetryPolicyServiceTests, NotificationMapperTests
│       │                 NotificationValidatorTests, NotificationOrchestratorTests
│       │                 DeadLetterServiceTests
│       └── Infrastructure/  SimulatedDispatcherTests, ChannelDispatcherTests
│                            NotificationRepositoryTests
│
└── docs/
    ├── architecture/   Architecture.md (this file)
    └── sequences/      happy-path.md, retry.md, dead-letter.md
```

## Key Design Decisions

| Decision | Rationale |
|----------|-----------|
| **RabbitMQ for queuing** | Decouples producers from consumers, supports DLX natively |
| **Simulated providers** | No API keys needed, runs on any machine, configurable failure rates |
| **Shared retry policy** | Single `RetryPolicyService` used by all channels (SOLID) |
| **Exponential backoff** | `BaseDelay × Multiplier^Attempt` — reduces provider load during outages |
| **Dead-letter as entity + queue** | DL persisted for audit + published to DLQ exchange for manual replay |
| **IChannelDispatcher interface** | Strategy pattern — adding a new channel requires only a new class + DI registration |
| **EF Core for persistence** | Full audit trail of every notification and every attempt |
| **BackgroundService** | Long-running, cancellation-aware, graceful shutdown |
| **Options pattern** | All config values bind to typed option classes, validated at startup |

## Technology Map

| Concern | Technology |
|---------|-----------|
| Runtime | .NET 10 |
| Messaging | RabbitMQ (RabbitMQ.Client 7.x) |
| Database | SQL Server (EF Core 10, SQL Server provider) |
| Logging | Serilog (Console sink) |
| Testing | xUnit + Moq + FluentAssertions + EF Core InMemory |
| Containerization | Docker + Docker Compose |
| CI/CD | GitHub Actions |
