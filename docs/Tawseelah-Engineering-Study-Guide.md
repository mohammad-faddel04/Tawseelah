# Tawseelah Engineering Onboarding Guide

This guide explains the architecture and design choices visible in the current codebase. It also distinguishes implemented behavior from planned work: Tawseelah has useful Domain and Application code, but the Infrastructure implementations and API source are not yet present in the workspace.

## Part 1: High-Level System Architecture

### The intended architecture

Tawseelah targets **.NET 10** and combines Clean Architecture, Domain-Driven Design (DDD), and CQRS with MediatR. The intended request flow is:

```text
Mobile app
   | HTTP
   v
API / composition root
   | sends a command or query through MediatR
   v
Application handler ---- uses Application-owned interfaces
   |                                  |
   | invokes domain behavior          +-- repository / read-port / service
   v                                               |
Domain entities and value objects                  v
                                          Infrastructure implementations
                                          (EF Core, PostgreSQL, cache, gateways)
```

The dependency direction is toward the center:

- **Domain** contains business concepts, rules, and events. It should not depend on EF Core, MediatR, the API, or Infrastructure.
- **Application** coordinates use cases. It references Domain and defines interfaces for external capabilities such as persistence.
- **Infrastructure** implements those interfaces using technologies such as EF Core, PostgreSQL, Redis, or a payment provider.
- **API** is the entry point and composition root: it configures dependencies, authentication, and HTTP endpoints, then dispatches requests.

The Application project references Domain and MediatR. Infrastructure references Application and has EF Core/PostgreSQL package references. However, the current Infrastructure project has no implementation source files, and the API project has no application source such as `Program.cs` or controllers. Treat the architecture as **partially implemented**, not as a fully running end-to-end system.

### CQRS and MediatR

CQRS separates **commands**, which request state changes, from **queries**, which request data.

Commands and queries implement the project's MediatR request interfaces in [ICommand.cs](../Tawseelah.Application/Abstractions/ICommand.cs) and [IQuery.cs](../Tawseelah.Application/Abstractions/IQuery.cs). Handlers implement [ICommandHandler.cs](../Tawseelah.Application/Abstractions/ICommandHandler.cs) or [IQueryHandler.cs](../Tawseelah.Application/Abstractions/IQueryHandler.cs). In this design, commands return a `Result` and queries return a `Result<T>`.

CQRS does **not** require separate databases, microservices, or different persistence technologies. Its main value here is making write behavior and screen-oriented reads distinct and easier to reason about.

### Why EF Core belongs in Infrastructure, not Application

EF Core is not universally "banned" from every Application layer; it is a boundary chosen for this project's Clean Architecture design.

Application should depend on **what it needs**, expressed as interfaces. Infrastructure should decide **how the data is fetched or saved**. This keeps handlers independent of a particular ORM or provider, makes them easier to unit test, and prevents persistence concerns from spreading into use-case code.

That separation is visible in the read-side contracts [IRiderReadPort.cs](../Tawseelah.Application/Abstractions/IRiderReadPort.cs) and [IDriverReadPort.cs](../Tawseelah.Application/Abstractions/IDriverReadPort.cs). They return DTOs, not EF entities. Infrastructure can implement these ports using EF Core projections with `.AsNoTracking()` without making Application reference EF.

### UI-driven read models: read ports versus write repositories

The existing ride queries—[GetActiveRideForRiderQuery](../Tawseelah.Application/Features/Rides/Queries/GetActiveRideForRider/GetActiveRideForRiderQuery.cs), [GetRideHistoryForRiderQuery](../Tawseelah.Application/Features/Rides/Queries/GetRideHistoryForRiderQuery/GetRideHistoryForRiderQuery.cs), and [GetRideByIdQuery](../Tawseelah.Application/Features/Rides/Queries/GetRideById/GetRideByIdQuery.cs)—illustrate the project's query direction. The added UI-focused queries use read ports such as `IRiderReadPort` and `IDriverReadPort`.

The distinction is:

- A **write repository** loads an aggregate so a command can invoke its business behavior. For example, `CashOutEarningsCommandHandler` loads a `Driver`, then calls `CashOutEarnings`.
- A **read port** returns a projection shaped for a screen, such as a driver dashboard or wallet overview. The handler doesn't load or mutate an aggregate.

The read port is an Application-owned contract; the EF Core implementation, including its projection and `.AsNoTracking()`, remains Infrastructure work. This avoids loading entire aggregates when a screen needs only a handful of fields.

## Part 2: The Domain Layer—the Heart of the System

### Rich domain models

A rich domain model puts business rules near the state they govern. Rather than allowing arbitrary public property setters, the entity exposes behavior such as `SetOnline`, `CashOutEarnings`, and `ChangeVehicle`. The entity can validate its current state, make an allowed transition, and raise an event as one operation.

For example, [Driver.cs](../Tawseelah.Domain/Entities/Driver.cs) keeps setters private. `SetOnline` checks whether the driver is active, currently offline, and has unexpired compliance documents before changing status. `CashOutEarnings` checks that the amount is positive and the balance is sufficient before subtracting funds.

This is safer than exposing a setter like `driver.Status = DriverStatus.Online`, which would allow callers to skip the rules. Private setters also clarify ownership: application code asks the aggregate to perform an operation rather than editing its internals.

A handler may still coordinate several aggregates or services. For example, accepting a ride can involve a `Ride`, a `Driver`, and a `Vehicle`. "Dumb orchestration" means the handler should avoid reimplementing domain decisions—not that it must contain no branching at all.

### The `Result` pattern

[Result.cs](../Tawseelah.Domain/Shared/Result.cs) represents expected success or failure explicitly:

- `Result.Success()` means an operation completed successfully.
- `Result.Failure("...")` represents a business rejection.
- `Result<T>` carries a value on success and a failure message otherwise.

This is useful for normal business outcomes: a driver cannot go online with expired documents, or a wallet does not have enough funds. Those are not necessarily exceptional runtime failures. Returning a `Result` makes the expected outcome visible to callers and allows handlers to propagate it consistently.

Exceptions still have a role. They are appropriate for unexpected failures and programming errors; some methods also use exceptions for invalid `null` arguments. `Result<T>.Value` throws if code tries to access the value after failure, which makes the correct `IsFailure` check important.

### Injected time and deterministic behavior

State-changing methods receive a `DateTimeOffset` instead of reading the system clock themselves. A handler obtains time from `TimeProvider.GetUtcNow()` and passes it into the domain operation.

For instance, [CashOutEarningsCommandHandler.cs](../Tawseelah.Application/Features/Driver/Command/CashOutEarnings/CashOutEarningsCommandHandler.cs) supplies the timestamp to the driver's cash-out method. That makes domain behavior deterministic in tests: a test can provide a fixed time, and event timestamps and state transitions can be verified without depending on the machine clock.

Using `DateTimeOffset` also preserves the offset at the boundary, while `GetUtcNow()` supplies UTC time for consistent persistence and audit records.

### Domain Events and auditability

[AggregateRoot.cs](../Tawseelah.Domain/Entities/AggregateRoot.cs) stores events raised by an aggregate. Operations such as accepting a ride or withdrawing driver earnings can add an event containing the entity ID and occurrence timestamp.

Events are valuable because they record **what happened**, not merely the latest state. They can support audit trails, notifications, analytics, or downstream workflows. For financial and ride-sharing systems, knowing that an earnings withdrawal occurred at a particular time is often more useful than seeing only the current balance.

However, the events are currently queued in memory on aggregate roots. I found no implemented `SaveChangesInterceptor`, event dispatcher, or MediatR publisher bridge in Infrastructure. The event records also implement the Domain's `IDomainEvent` abstraction rather than MediatR's notification interface. So events are being **raised**, but reliable event delivery is not yet implemented.

### Value Objects: `Money` and `Location`

A value object is defined by its value rather than by a separate identity. [Money.cs](../Tawseelah.Domain/ValueObjects/Money.cs) is an immutable record with a private constructor. It restricts currency to JOD, prevents negative values through `Create`, and rounds amounts to three decimal places. Its arithmetic methods return `Result<Money>`, so invalid arithmetic is explicit.

This centralizes monetary rules instead of having each handler interpret decimals independently. The JOD-only rule is also a product constraint: if Tawseelah later supports multiple currencies, the value object and its operations need to represent and validate currency compatibility.

Similarly, `Location` is constructed through a factory that checks valid latitude and longitude ranges. Such factories protect invariants at the point where a value enters the domain.

## Part 3: Application Layer and C# Mechanics

### The "Fetch -> Mutate -> Check -> Save" pattern

A typical write handler does the following:

1. Fetch the aggregate through a repository interface.
2. Return a failure if the aggregate does not exist.
3. Call the domain method with the request data and injected timestamp.
4. Return the domain failure if the operation is not allowed.
5. Save changes once through `IUnitOfWork`.

`CashOutEarningsCommandHandler` is a compact example. It does not calculate the new balance or duplicate the insufficient-funds rule; those responsibilities belong to `Driver.CashOutEarnings`. The handler coordinates loading, invocation, error propagation, and persistence.

```csharp
var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
if (driver is null)
    return Result.Failure("Driver not found.");

var result = driver.CashOutEarnings(
    request.Amount,
    request.Currency,
    _timeProvider.GetUtcNow());

if (result.IsFailure)
    return result;

await _unitOfWork.SaveChangesAsync(cancellationToken);
return Result.Success();
```

This pattern is not a rigid rule for every use case. Creating an aggregate uses a domain factory; a complex workflow may coordinate multiple aggregates or an external service. The goal is to keep business invariants in the Domain and orchestration in Application.

### `Task`, `async`, and `await`

Repository and handler methods often return `Task<Result>` or `Task<Result<T>>` because database, cache, and network operations are I/O-bound.

`await` does **not** normally dedicate a thread to waiting for the database. The method pauses when it reaches an incomplete asynchronous operation, allowing the thread to serve other work. Once the operation completes, the method continues. This improves server throughput compared with blocking a thread while waiting on I/O.

The domain operation itself is usually synchronous: it updates in-memory state and returns a `Result`. The handler awaits the operations that may involve I/O, such as repository reads and `SaveChangesAsync`.

### Why pass `CancellationToken`

A `CancellationToken` lets an upstream caller—often the HTTP request—signal that the work is no longer needed. Passing it through the handler to repositories and other asynchronous dependencies allows those operations to stop cooperatively.

Cancellation is not an automatic rollback mechanism. A dependency must observe the token, and behavior near a database commit depends on when cancellation occurs. Pass the token consistently, but use transactions and idempotency where correctness depends on atomicity.

### Why commands and DTOs use records

Commands and many DTOs are positional `record` types: concise immutable message-like values with value-based equality. A command expresses the data of a request; it is not the object that performs the behavior. A handler receives it and coordinates the use case.

Records are a good fit for commands and read projections because they are typically created, passed, and then treated as values. They are not mandatory for all C# types: mutable infrastructure entities or objects with identity and lifecycle may be better represented by classes.

Validators are separate classes, as in the project's FluentValidation pattern. They can reject malformed input early, but they should not replace domain checks: the entity remains responsible for protecting its own invariants.

## Part 4: Infrastructure and Data Flow

### `IUnitOfWork`

[IUnitOfWork.cs](../Tawseelah.Application/Abstractions/IUnitOfWork.cs) gives Application one persistence boundary: `SaveChangesAsync`. The intent is for repositories participating in a use case to share the same scoped persistence context, then have the handler commit once after successful domain operations.

This is preferable to handlers calling `_dbContext.SaveChanges()` directly because it keeps EF Core out of Application and lets Infrastructure choose the persistence implementation. It also helps make a multi-aggregate command save as one unit—provided the Infrastructure implementation uses a shared context and appropriate transaction semantics.

`IUnitOfWork` is currently only an interface. The Infrastructure project has EF Core and PostgreSQL package references, but I found no concrete unit-of-work, repository, or DbContext source in the workspace. Therefore the exact transaction behavior is still to be implemented.

### Planned event persistence and publishing

A `SaveChangesInterceptor` could participate in capturing domain events, but it should be designed carefully. Directly publishing events before the database commit risks announcing a change that later rolls back. Publishing only after commit risks losing the event if the process crashes between the commit and publication.

A robust financial-system design is the **transactional outbox**:

1. Before or during persistence, collect events from tracked aggregates.
2. Convert them to outbox records and save those records in the same database transaction as the aggregate changes.
3. A background dispatcher reads unpublished outbox records and publishes notifications through MediatR or a message broker.
4. Mark records as published, with retries and idempotency.
5. Clear in-memory aggregate events only after they have been safely captured for delivery.

An interceptor can help capture events, but it does not by itself guarantee reliable delivery. The outbox and dispatcher provide that reliability. This is a **design to implement**, not functionality currently present in Tawseelah.

## Part 5: PostgreSQL, Redis, and SignalR—who does what?

These technologies solve different problems. A useful first picture is:

```text
PostgreSQL  = durable business records (rides, drivers, payments)
Redis       = fast, temporary access to live driver locations
SignalR     = push live ride updates to connected apps
```

They are not interchangeable. PostgreSQL is the intended source of truth for business state. Redis is intended to make frequently changing location data fast to write and search. SignalR is intended to deliver updates to app clients without making them repeatedly ask the server for changes.

### What does "port" mean?

A **port** is a boundary: it names a capability one part of the application needs, without saying which technology will provide it. In this codebase, a port is usually a C# interface in `Tawseelah.Application/Abstractions`. The handler depends on that interface, while a separate **adapter** implements it using a particular technology.

Think of a wall socket: the socket defines how power is requested, but it does not define how the power station generates electricity. Similarly, `IDriverLocationCache` defines location-cache operations, while a Redis adapter would decide how those operations use Redis.

```text
Application handler -> port (interface) <- adapter (implementation) -> technology
                                              Redis / PostgreSQL / SignalR
```

Ports are often grouped by which direction the request travels:

- An **inbound port** is a way to ask the application to perform a use case, such as a command or query handled by an `ICommandHandler` or `IQueryHandler`. An HTTP endpoint or another client can call into that use case. This workspace has the Application handlers, but does not yet have API endpoint source to show the HTTP adapter.
- An **outbound port** is a capability a use case needs from outside itself. Repository, read-port, cache, unit-of-work, and update-publisher interfaces are examples. Infrastructure or API code supplies adapters for them.

The word "port" describes the architectural role; the project does not have a separate `IPort` base type. An interface is a port when it defines a boundary between the application and an outside capability.

#### Example: the dashboard read port

[IDriverReadPort.cs](../Tawseelah.Application/Abstractions/IDriverReadPort.cs) is an outbound port that asks for dashboard-shaped data. [GetDriverDashboardQueryHandler.cs](../Tawseelah.Application/Features/Driver/Queries/GetDriverDashboard/GetDriverDashboardQueryHandler.cs) uses it like this:

```csharp
var dashboard = await _driverReadPort.GetDashboardAsync(
    request.DriverId,
    cancellationToken);

if (dashboard is null)
    return Result.Failure<DriverDashboardResponse>("Driver not found.");

return Result.Success(dashboard);
```

The handler does not know whether the data came from PostgreSQL, a SQL projection, or another approved source. It only knows the port's promise: request a dashboard for this driver and receive a `DriverDashboardResponse` or `null`. A future adapter can implement the query, likely with EF Core and PostgreSQL. That adapter does not exist in this workspace yet.

#### Repository port versus read port

The names can be confusing, because both are ports:

- [IDriverRepository.cs](../Tawseelah.Application/Abstractions/IDriverRepository.cs) is a write-side/domain repository port. It returns a `Driver` entity so a command can ask that entity to enforce a business rule, such as changing the driver's status.
- [IDriverReadPort.cs](../Tawseelah.Application/Abstractions/IDriverReadPort.cs) is a read-side port. It returns response DTOs already shaped for a screen, such as the dashboard, active ride, or pending offers. A query usually does not need to load and modify a whole `Driver` aggregate.

This distinction helps select the right tool: use a repository when the use case needs to work with domain behavior; use a read port when it needs to display data. Both hide data-access details from Application.

#### What happens at runtime?

When the app is fully wired, dependency injection connects each port to an adapter at startup. A handler requests `IDriverReadPort`; the dependency-injection container supplies its registered implementation. The handler then calls the interface normally. It does not construct the adapter itself or check whether it is backed by PostgreSQL.

```text
1. A query handler receives IDriverReadPort in its constructor.
2. The container provides the registered adapter for that interface.
3. The handler calls GetDashboardAsync(...).
4. The adapter fetches/maps the data and returns the DTO.
5. The handler converts missing data or success into a Result.
```

If no implementation is registered, the application generally cannot construct that handler at runtime. In Tawseelah, the Infrastructure adapters and API dependency-injection setup are still missing, so this wiring is a description of the intended setup—not a currently working service path.

### Interfaces are contracts; implementations do the work

An interface describes operations that Application code is allowed to request. It does not contain the code that connects to a database, Redis server, or SignalR hub. For example, [IDriverLocationCache.cs](../Tawseelah.Application/Abstractions/IDriverLocationCache.cs) says that a caller can upsert a driver's location, find nearby drivers, and remove a location. An Infrastructure class would need to implement those methods using a Redis client.

The same idea applies to [IDriverRepository.cs](../Tawseelah.Application/Abstractions/IDriverRepository.cs), [IUnitOfWork.cs](../Tawseelah.Application/Abstractions/IUnitOfWork.cs), and [IRideUpdatesPublisher.cs](../Tawseelah.Application/Abstractions/IRideUpdatesPublisher.cs). Application depends on these contracts; the API's dependency-injection setup is expected to connect each interface to a concrete implementation at startup.

**Important current status:** the Infrastructure project references EF Core and the PostgreSQL provider, but it has no implementation source files in this workspace. There is no Redis or SignalR implementation source, and no API startup code registering implementations. `IDriverLocationCache` and `IRideUpdatesPublisher` therefore describe intended capabilities; they do not prove Redis or SignalR is currently running or connected. The ride publisher interface is not yet called by any handler.

### PostgreSQL: durable application data

The intended PostgreSQL path is:

```text
Application handler
    -> repository interface loads or adds a Domain entity
    -> handler asks the entity to perform a business operation
    -> IUnitOfWork.SaveChangesAsync()
    -> Infrastructure's EF Core DbContext writes to PostgreSQL
```

For example, `IDriverRepository.GetByIdAsync(id, cancellationToken)` means "give this use case the driver with this ID." `IUnitOfWork.SaveChangesAsync(cancellationToken)` means "persist the changes tracked for this use case." The handler does not need to know about SQL, a connection string, EF Core, or the PostgreSQL driver.

The repository interface itself does not name PostgreSQL; PostgreSQL is the provider currently referenced by the Infrastructure project. The exact table mapping, query behavior, transaction configuration, and database connection are not implemented here. In the intended design, repositories used by one handler share the same scoped DbContext so a single save can persist their tracked changes together.

### Redis: fast lookup for live driver locations

Driver GPS coordinates change often. Keeping the latest location in a fast spatial index lets the system search for drivers near a pickup point without scanning every driver's durable profile record. The cache contract is:

- `UpsertLocationAsync(...)`: add or replace a driver's current location.
- `GetNearbyActiveDriversAsync(pickupLocation, radiusInKilometers, ...)`: return IDs for drivers found within the requested radius.
- `RemoveLocationAsync(...)`: remove a driver from the live-location map, for example when going offline.

These operations are declared in `IDriverLocationCache`; its comment describes Redis geospatial search. The interface does not define Redis key names, expiration, or stale-location handling—those belong in a future implementation.

Here is an abbreviated version of the **real flow** in [UpdateDriverLocationCommandHandler.cs](../Tawseelah.Application/Features/Driver/Command/UpdateDriverLocation/UpdateDriverLocationCommandHandler.cs):

```csharp
var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
if (driver is null)
    return Result.Failure("Driver not found.");

var location = Location.Create(request.Latitude, request.Longitude);
if (location.IsFailure)
    return Result.Failure(location.Error);

var timestamp = _timeProvider.GetUtcNow();
var result = driver.UpdateLocation(location.Value, timestamp);
if (result.IsFailure)
    return result;

await _unitOfWork.SaveChangesAsync(cancellationToken); // durable driver update
await _driverLocationCache.UpsertLocationAsync(
    driver.Id, location.Value, timestamp, cancellationToken); // fast live-location update
```

In plain language: load the driver, reject invalid coordinates, let the Domain decide whether the update is allowed, save the driver's change, and then update the live-location cache. [GoOfflineCommandHandler.cs](../Tawseelah.Application/Features/Driver/Command/GoOffline/GoOfflineCommandHandler.cs) follows a similar idea: save the driver's offline status, then remove the driver's location from the cache.

PostgreSQL and Redis are separate systems, so these two writes are **not one atomic transaction**. If the database save succeeds and Redis fails, the driver update is saved but the live map may be out of date. The handler currently has no retry or repair mechanism for that case. This is an important production concern, not something the interface alone solves.

### SignalR: push updates to connected clients

SignalR is for server-to-client communication. Instead of the rider's app asking "has my ride changed?" every few seconds, the server can push an update when the ride changes. The Application contract [IRideUpdatesPublisher.cs](../Tawseelah.Application/Abstractions/IRideUpdatesPublisher.cs) exposes three kinds of messages:

- `PublishRideUpdateAsync(RideUpdate ...)`: send a ride's current status and related display information.
- `PublishOfferAsync(driverId, RideOffer ...)`: send a ride offer to a driver.
- `PublishDriverLocationAsync(rideId, driverId, location ...)`: send a driver's location for a ride.

`RideUpdate`, `RideOffer`, and `DriverSummary` are message-shaped records. They carry data for clients; they are not database entities. A future SignalR adapter would implement `IRideUpdatesPublisher`, use a SignalR hub context to send those records, and the API would configure the hub route and any client groups/authorization rules. The interface does not specify those group names or guarantee delivery if a client is disconnected.

The intended flow for a live ride-status change would look like:

```text
HTTP command -> handler -> domain ride transition -> save to PostgreSQL
                                      |
                                      +-> publisher -> SignalR -> connected rider/driver apps
```

Saving first matters: the app should not be told that a ride was accepted if the durable save failed. SignalR is a live notification channel, not a replacement for saving the ride or retrieving it later. If durable, retryable notifications are required, a transactional outbox is a common design; it is not implemented in this workspace.

Also note what the existing handlers do **not** do yet: [AcceptRideCommandHandler.cs](../Tawseelah.Application/Features/Rides/Commands/AcceptRide/AcceptRideCommandHandler.cs) saves the ride/driver changes but does not publish a SignalR update. [RequestRideCommandHandler.cs](../Tawseelah.Application/Features/Rides/Commands/RequestRide/RequestRideCommandHandler.cs) creates and saves a ride, but does not search the Redis cache for nearby drivers or send offers. Those are planned integration points, not current behavior.

### A quick way to reason about the three

When reading a handler, ask:

1. **What must remain true after a restart?** That belongs in the durable database path (repository plus unit of work).
2. **What is changing frequently and needs fast lookup?** That may use a cache such as the driver-location interface.
3. **Who needs to hear about a change right now?** That may use a publisher such as the SignalR adapter.

The handler coordinates these steps; the Domain owns business rules; Infrastructure supplies the technology-specific implementation. Keep these roles separate when adding features.

## Key takeaways

- Domain entities own business invariants; Application handlers coordinate use cases.
- `Result` communicates expected business failures, while exceptions remain for unexpected or programmer-error cases.
- Injected timestamps make domain behavior deterministic and auditable.
- Write repositories load aggregates; read ports return screen-shaped projections.
- PostgreSQL is the intended durable store; Redis is intended for fast live-location lookup; SignalR is intended for live client notifications.
- Application interfaces are contracts, not proof that an external service is already implemented or running.
- Domain Events are currently collected but not dispatched or persisted through an outbox.
- The Application and Domain code exist, but API endpoints and Infrastructure implementations are still needed to run the system end-to-end.
