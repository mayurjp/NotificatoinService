# Notification Service

A production-inspired **.NET 10 Worker Service** that processes notifications through multiple channels (Email, SMS, Push) with **retry**, **exponential backoff**, and **dead-letter queue** support.

## Architecture

```
Producer → RabbitMQ → Worker (BackgroundService) → Orchestrator → Channel Dispatcher
                                                        │
                                                    ┌───┴──────────────┐
                                                    ▼                  ▼
                                               Retry (Exponential     Dead-Letter
                                                 Backoff)             Queue
```

## Features

- **Multi-Channel**: Email, SMS, and Push notification dispatch
- **Reliable Delivery**: RabbitMQ message queuing with consumer acknowledgments
- **Retry Policy**: Exponential backoff (1s → 2s → 4s, configurable)
- **Dead-Letter Queue**: Exhausted notifications moved to DLQ for inspection
- **Persistence**: SQL Server + EF Core for full audit trail
- **Clean Architecture**: Domain → Application → Infrastructure → Worker
- **Structured Logging**: Serilog with JSON structured output
- **Unit Tests**: xUnit + Moq + FluentAssertions

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (for RabbitMQ and SQL Server)

## Quick Start

```bash
# Start infrastructure
docker compose up -d rabbitmq sqlserver

# Build and run the worker
dotnet build
dotnet run --project src/NotificationService.Worker
```

## Configuration

Edit `src/NotificationService.Worker/appsettings.json`:

```json
{
  "RabbitMq": {
    "HostName": "localhost",
    "Port": 5672,
    "ExchangeName": "notifications.exchange",
    "QueueName": "notifications.queue"
  },
  "Retry": {
    "MaxAttempts": 3,
    "BaseDelaySeconds": 1,
    "BackoffMultiplier": 2
  },
  "Channels": {
    "Email": { "SimulatedFailureRate": 0.2 },
    "Sms": { "SimulatedFailureRate": 0.15 },
    "Push": { "SimulatedFailureRate": 0.25 }
  }
}
```

## Publishing a Notification

Publish a JSON message to RabbitMQ manually or programmatically:

```json
{
  "externalId": "msg-001",
  "channel": "email",
  "recipient": "user@example.com",
  "subject": "Welcome",
  "body": "Hello from Notification Service!"
}
```

Exchange: `notifications.exchange` | Routing Key: `notification.email`

## Running Tests

```bash
dotnet test
```

## Project Structure

```
src/
  NotificationService.Domain/        Entities, Enums, Value Objects
  NotificationService.Application/   Orchestrator, Retry Policy, Interfaces
  NotificationService.Infrastructure/ EF Core, RabbitMQ, Dispatchers
  NotificationService.Worker/        Program.cs, BackgroundService
tests/
  NotificationService.Tests/         xUnit unit tests
```

## Docker Compose

```bash
# Start all services
docker compose up -d

# View logs
docker compose logs -f worker

# Stop all
docker compose down
```

## RabbitMQ Management UI

After starting Docker Compose: http://localhost:15672 (guest/guest)
