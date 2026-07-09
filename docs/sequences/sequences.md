# Sequence Diagrams

## Happy Path — Successful Email Dispatch

```mermaid
sequenceDiagram
    actor Producer
    participant RabbitMQ
    participant Worker as ConsumerWorker
    participant Orchestrator
    participant Dispatcher as EmailDispatcher
    participant Database as SQL Server

    Producer->>RabbitMQ: Publish(notification.email)
    RabbitMQ->>Worker: Deliver message
    Worker->>Orchestrator: ProcessAsync(message)
    Orchestrator->>Orchestrator: Validate(message)
    Orchestrator->>Database: GetByExternalId()
    Database-->>Orchestrator: null (new)
    Orchestrator->>Database: AddAsync(notification)
    Orchestrator->>Database: SaveChanges()
    Orchestrator->>Database: MarkProcessing + Update + Save
    Orchestrator->>Dispatcher: DispatchAsync()
    Dispatcher->>Dispatcher: Simulate delivery (~200ms)
    Dispatcher-->>Orchestrator: DispatchResult.Success
    Orchestrator->>Database: AddAttempt + MarkDelivered + Save
    Orchestrator-->>Worker: Complete
    Worker->>RabbitMQ: BasicAck
```

## Retry with Exponential Backoff

```mermaid
sequenceDiagram
    actor Producer
    participant RabbitMQ
    participant Worker as ConsumerWorker
    participant Orchestrator
    participant Retry as RetryPolicyService
    participant Dispatcher as SmsDispatcher
    participant Database as SQL Server

    Producer->>RabbitMQ: Publish(notification.sms)
    RabbitMQ->>Worker: Deliver message
    Worker->>Orchestrator: ProcessAsync(message)
    Orchestrator->>Database: GetByExternalId()
    Database-->>Orchestrator: notification (RetryCount=0)

    Note over Orchestrator: Attempt 1
    Orchestrator->>Dispatcher: DispatchAsync()
    Dispatcher-->>Orchestrator: Failure (SIM error)
    Orchestrator->>Database: IncrementRetry + AddAttempt + Save
    Orchestrator->>Retry: ShouldRetry(1, 3)?
    Retry-->>Orchestrator: true
    Orchestrator->>Retry: CalculateBackoffDelay(1)
    Retry-->>Orchestrator: 2 seconds
    Orchestrator->>Orchestrator: Task.Delay(2000ms)

    Note over Orchestrator: Attempt 2
    Orchestrator->>Dispatcher: DispatchAsync()
    Dispatcher-->>Orchestrator: Failure (SIM error)
    Orchestrator->>Database: IncrementRetry + AddAttempt + Save
    Orchestrator->>Retry: ShouldRetry(2, 3)?
    Retry-->>Orchestrator: true
    Orchestrator->>Retry: CalculateBackoffDelay(2)
    Retry-->>Orchestrator: 4 seconds
    Orchestrator->>Orchestrator: Task.Delay(4000ms)

    Note over Orchestrator: Attempt 3
    Orchestrator->>Dispatcher: DispatchAsync()
    Dispatcher-->>Orchestrator: Success!
    Orchestrator->>Database: AddAttempt + MarkDelivered + Save
    Orchestrator-->>Worker: Complete
    Worker->>RabbitMQ: BasicAck
```

## Retries Exhausted → Dead-Letter Queue

```mermaid
sequenceDiagram
    actor Producer
    participant RabbitMQ
    participant Worker as ConsumerWorker
    participant Orchestrator
    participant Retry as RetryPolicyService
    participant Dispatcher as PushDispatcher
    participant DLQService as DeadLetterService
    participant Database as SQL Server
    participant DLQ_Exchange as DLQ Exchange

    Producer->>RabbitMQ: Publish(notification.push)
    RabbitMQ->>Worker: Deliver message
    Worker->>Orchestrator: ProcessAsync(message)
    Orchestrator->>Database: GetByExternalId()
    Database-->>Orchestrator: notification (RetryCount=0)

    Note over Orchestrator: Attempts 1-3 all fail

    Orchestrator->>Orchestrator: RetryCount = 3
    Orchestrator->>Retry: ShouldRetry(3, 3)?
    Retry-->>Orchestrator: false — EXHAUSTED

    Orchestrator->>DLQService: MoveToDeadLetterAsync(notification, "Max retries exhausted")
    DLQService->>DLQService: new DeadLetter(notification, error)
    DLQService->>Database: AddAsync(deadLetter)
    DLQService->>Database: MarkFailed(notification)
    DLQService->>Database: SaveChanges()

    DLQService->>DLQ_Exchange: Publish(deadletter.push, body)
    DLQ_Exchange-->>DLQ_Exchange: Route to DLQ

    DLQService-->>Orchestrator: Complete
    Orchestrator-->>Worker: Complete
    Worker->>RabbitMQ: BasicAck

    Note over DLQ_Exchange: Dead-letter available<br/>for manual inspection/replay
```

## Idempotency — Already Delivered

```mermaid
sequenceDiagram
    participant Worker as ConsumerWorker
    participant Orchestrator
    participant Database as SQL Server

    Worker->>Orchestrator: ProcessAsync(message)
    Orchestrator->>Orchestrator: Validate(message)
    Orchestrator->>Database: GetByExternalId()
    Database-->>Orchestrator: notification (Status=Delivered)

    Note over Orchestrator: Already delivered — skip
    Orchestrator-->>Worker: Complete (no-op)
    Worker->>RabbitMQ: BasicAck
```

## Full Lifecycle State Machine

```mermaid
stateDiagram-v2
    [*] --> Pending: Message received
    Pending --> Processing: Orchestrator picks up
    Processing --> Processing: Retry (exponential backoff)
    Processing --> Delivered: Dispatch succeeds
    Processing --> Failed: All retries exhausted
    Failed --> DeadLetter: DLQService persists + publishes
    Failed --> [*]
    Delivered --> [*]
    DeadLetter --> [*]
```
