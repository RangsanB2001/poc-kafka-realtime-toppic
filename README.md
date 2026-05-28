# Kafka Realtime Feed POC (.NET 8 / Worker Service / Clean Architecture)

This project is a Kafka realtime feed POC written in C#/.NET 8. The producer and consumer are implemented as .NET Worker Services using Generic Host, dependency injection, logging, graceful shutdown, and clean layer boundaries.

## Project Structure

```text
src/
  RealtimeFeed.Domain/          Domain entities
  RealtimeFeed.Application/     Use cases, ports, app models, options
  RealtimeFeed.Infrastructure/  Kafka adapters, DI registration, environment config
  RealtimeFeed.Producer/        Producer Worker Service
  RealtimeFeed.Consumer/        Consumer Worker Service
```

Dependency direction:

```text
Producer / Consumer -> Infrastructure -> Application -> Domain
Producer / Consumer -> Application
```

Kafka stays in `Infrastructure`. The `Application` layer depends only on ports:

- `IMarketTickPublisher`
- `IMarketTickConsumer`
- `ITopicProvisioner`

## Runtime Flow

```text
ProducerWorker
  -> PublishRealtimeFeedUseCase
  -> IMarketTickPublisher
  -> Kafka topic: realtime.feed.market-ticks
  -> IMarketTickConsumer
  -> ConsumeRealtimeFeedUseCase
  -> ConsumerWorker
```

## Worker Behavior

- `RealtimeFeed.Producer` runs `ProducerWorker` as a hosted background service.
- `RealtimeFeed.Consumer` runs `ConsumerWorker` as a hosted background service.
- Both services use `ILogger<T>` instead of direct `Console.WriteLine`.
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

## Configuration

Environment variables:

```powershell
$env:KAFKA_BOOTSTRAP_SERVERS="localhost:9094"
$env:KAFKA_TOPIC="realtime.feed.market-ticks"
$env:FEED_SYMBOLS="AAPL,MSFT,PTT,KBANK,BTCUSDT"
$env:FEED_INTERVAL_MS="250"
$env:CONSUMER_GROUP_ID="realtime-feed-console"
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
