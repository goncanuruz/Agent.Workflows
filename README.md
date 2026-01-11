# Microsoft.Agent.Workflows.Sample

A production-quality reference implementation demonstrating Agent-based Workflow orchestration using .NET 9, inspired by Microsoft Agent Framework concepts.

## Architecture Overview

This sample implements a **Clean Architecture** approach with clear separation of concerns:

```
┌─────────────────────────────────────────────────────────────┐
│                         API Layer                            │
│                    (Minimal API - .NET 9)                   │
└──────────────────────┬──────────────────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────────────────┐
│                   Application Layer                          │
│  ┌──────────┐  ┌──────────┐  ┌────────────────────┐        │
│  │  Agents  │  │Workflows │  │  Workflow Steps    │        │
│  └──────────┘  └──────────┘  └────────────────────┘        │
└──────────────────────┬──────────────────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────────────────┐
│                Infrastructure Layer                          │
│              (Agent Invoker, DI Setup)                       │
└──────────────────────┬──────────────────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────────────────┐
│                    Domain Layer                              │
│              (Entities, Enums, Business Logic)              │
└─────────────────────────────────────────────────────────────┘
```

## Core Concepts

### Agent

An **Agent** is an autonomous actor that can execute complex logic independently. Agents:
- Have a unique name
- Operate on a shared `WorkflowContext`
- Are stateless and can be invoked by workflows or steps
- Represent intelligent actors that can make decisions

**Example:** `OrderAgent` finalizes order processing, `NotificationAgent` sends notifications.

### Workflow

A **Workflow** orchestrates the execution of multiple steps in a defined sequence. Workflows:
- Execute steps in order
- Manage the overall process lifecycle
- Can invoke agents for specialized tasks
- Support branching and conditional logic (extensible)

**Example:** `OrderWorkflow` orchestrates order validation, stock reservation, and notifications.

### Workflow Step

A **WorkflowStep** is a discrete, stateless unit of work within a workflow. Steps:
- Execute a single responsibility
- Read from and write to `WorkflowContext`
- Are executed sequentially (by default)
- Can invoke agents for specialized processing

**Example:** `ValidateOrderStep`, `ReserveStockStep`, `SendNotificationStep`.

### Workflow Context

`WorkflowContext` is a **type-safe shared memory** that passes state between steps and agents:
- Thread-safe concurrent dictionary
- Strongly-typed `Get<T>` and `Set<T>` methods
- Acts as the communication backbone of the workflow

## Execution Flow

```
POST /run-order-workflow
    │
    ├─> Create WorkflowContext
    ├─> Initialize Order entity
    ├─> Set Order in context
    │
    └─> Execute OrderWorkflow
          │
          ├─> Step 1: ValidateOrderStep
          │     └─> Validates order data
          │     └─> Sets ValidationResult in context
          │
          ├─> Step 2: ReserveStockStep
          │     └─> Reserves stock
          │     └─> Sets StockReservationId in context
          │
          ├─> Step 3: SendNotificationStep
          │     └─> Invokes NotificationAgent
          │           └─> Sends notification message
          │
          └─> Invoke OrderAgent
                └─> Finalizes order processing
                └─> Marks order as completed

    Return result with Order status and metadata
```

## Project Structure

```
/src
  /Agent.Workflows.Api              → Minimal API endpoints
  /Agent.Workflows.Application      → Business logic (Agents, Workflows, Steps)
  /Agent.Workflows.Infrastructure   → Infrastructure concerns (AgentInvoker)
  /Agent.Workflows.Domain           → Domain entities and enums

/tests
  /Agent.Workflows.Tests            → Unit tests
```

## How to Run

### Prerequisites

- .NET 9 SDK

### Steps

1. **Clone the repository**

```bash
git clone <repository-url>
cd Microsoft.Agent.Workflows.Sample
```

2. **Build the solution**

```bash
dotnet build
```

3. **Run tests**

```bash
dotnet test
```

4. **Run the API**

```bash
cd src/Agent.Workflows.Api
dotnet run
```

5. **Test the endpoint**

```bash
curl -X POST http://localhost:5000/run-order-workflow \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "CUST-001",
    "totalAmount": 150.00,
    "items": ["Product A", "Product B"]
  }'
```

**Expected Response:**

```json
{
  "success": true,
  "order": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "customerId": "CUST-001",
    "totalAmount": 150.00,
    "status": "Completed",
    "items": ["Product A", "Product B"],
    "createdAt": "2026-01-11T10:00:00Z",
    "updatedAt": "2026-01-11T10:00:05Z"
  },
  "workflowCompletedAt": "2026-01-11T10:00:05Z",
  "notificationMessage": "Order 3fa85f64-5717-4562-b3fc-2c963f66afa6 for customer CUST-001 has been processed successfully"
}
```

## Key Design Decisions

### Dependency Injection

- Uses **Scrutor** for automatic assembly scanning and registration
- All dependencies injected via constructor
- No service locator pattern

### Async/Await

- All operations are asynchronous
- `CancellationToken` propagated throughout the call chain

### Testability

- Interfaces for all abstractions (`IAgent`, `IWorkflow`, `IWorkflowStep`)
- Stateless components enable easy unit testing
- Mock-friendly design using constructor injection

### Extensibility

- New agents can be added by implementing `IAgent`
- New steps can be added by implementing `IWorkflowStep`
- Workflows can be extended with branching, error handling, and conditional logic

## Dependencies

- **.NET 9** - Target framework
- **Scrutor** - Assembly scanning and decoration
- **xUnit** - Unit testing framework
- **NSubstitute** - Mocking framework

## License

MIT

## Contributing

Contributions are welcome! Please submit issues or pull requests.
