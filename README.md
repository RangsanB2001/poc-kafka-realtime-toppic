# Kafka Realtime Feed POC (.NET 8 / Worker Service / Clean Architecture / Outbox Pattern)

This project is a Kafka realtime feed POC written in C#/.NET 8. The producer and consumer are implemented as .NET Worker Services using Generic Host, dependency injection, logging, graceful shutdown, clean layer boundaries, and a transactional outbox flow.

## Project Structure

```text
src/
  RealtimeFeed.Domain/          Domain entities
  RealtimeFeed.Application/     Use cases, ports, app models, options
  RealtimeFeed.Infrastructure/  Kafka adapters, SQLite outbox, DI registration, environment config
  RealtimeFeed.Producer/        Producer Worker Service and Outbox Dispatcher
  RealtimeFeed.Consumer/        Consumer Worker Service
```

Dependency direction:

```text
Producer / Consumer -> Infrastructure -> Application -> Domain
Producer / Consumer -> Application
```

Kafka and SQLite stay in `Infrastructure`. The `Application` layer depends only on ports:

- `IMarketTickOutboxWriter`
- `IOutboxMessageStore`
- `IMarketTickPublisher`
- `IMarketTickConsumer`
- `ITopicProvisioner`

## Outbox Pattern Flow

```text
ProducerWorker
  -> EnqueueRealtimeFeedUseCase
  -> IMarketTickOutboxWriter
  -> SQLite transaction
       1. INSERT market_ticks
       2. INSERT outbox_messages
  -> DispatchOutboxMessagesUseCase
  -> IOutboxMessageStore.GetPendingAsync
  -> IMarketTickPublisher
  -> Kafka topic: realtime.feed.market-ticks
  -> IOutboxMessageStore.MarkAsPublishedAsync
  -> ConsumerWorker
```

The producer no longer publishes directly to Kafka from the feed generation loop. It first saves the business record and the outbox message in the same SQLite transaction. A dispatcher loop then reads pending outbox rows, publishes them to Kafka, and marks them as published.

## Worker Behavior

- `RealtimeFeed.Producer` runs one hosted worker with two internal loops:
  - enqueue simulated feed data into SQLite outbox
  - dispatch pending outbox messages to Kafka
- `RealtimeFeed.Consumer` runs a hosted worker that consumes Kafka messages.
- Both services use `ILogger<T>`.
- `Ctrl+C` triggers graceful shutdown through the host cancellation token.
- Kafka producer flushes before shutdown.
- Consumer commits offsets after a message is yielded to the application flow.

## Prerequisites

- .NET SDK 8
- Docker Desktop

## Run Kafka

```powershell
docker compose up -d
```

Kafka UI:

```text
http://localhost:8080
```

## Run Consumer Worker

Open the first terminal:

```powershell
dotnet run --project src\RealtimeFeed.Consumer
```

## Run Producer Worker

Open the second terminal:

```powershell
dotnet run --project src\RealtimeFeed.Producer
```

The producer creates the Kafka topic automatically if it does not already exist.

## Outbox Database

Default SQLite file:

```text
outbox/realtime-feed-outbox.db
```

Tables:

- `market_ticks`: the local business table
- `outbox_messages`: pending/published integration messages

A published row has `published_at_utc` filled. Failed dispatch attempts increment `retry_count` and write `error`.

## Configuration

Environment variables:

```powershell
$env:KAFKA_BOOTSTRAP_SERVERS="localhost:9094"
$env:KAFKA_TOPIC="realtime.feed.market-ticks"
$env:FEED_SYMBOLS="AAPL,MSFT,PTT,KBANK,BTCUSDT"
$env:FEED_INTERVAL_MS="250"
$env:CONSUMER_GROUP_ID="realtime-feed-console"
$env:OUTBOX_DB_PATH="outbox/realtime-feed-outbox.db"
$env:OUTBOX_DISPATCH_INTERVAL_MS="500"
$env:OUTBOX_BATCH_SIZE="20"
```

## Stop

Stop producer and consumer with `Ctrl+C`.

Stop Kafka:

```powershell
docker compose down
```

Remove Kafka data volume:

```powershell
docker compose down -v
```
