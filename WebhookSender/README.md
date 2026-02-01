# Webhook Sender

Console application that sends webhooks with HMAC-SHA256 signature verification and retry logic.

## Projects

### WebhookSender
Sends POST requests to a webhook endpoint with:
- JSON payload (paymentId, orderId, status, amount)
- X-Signature header (HMAC-SHA256 of body using "shared-secret")
- X-Event-Id header (unique GUID per attempt)
- Exponential backoff retry (up to 5 attempts: 1s, 2s, 4s, 8s delays)

### WebhookReceiver
Simple webhook receiver that:
- Listens on http://localhost:5102
- Validates HMAC-SHA256 signature
- Logs received webhooks to console

## Usage

**Terminal 1 - Start Receiver:**
```bash
cd WebhookReceiver
dotnet run
```

**Terminal 2 - Run Sender:**
```bash
cd WebhookSender
dotnet run
```

## Configuration

- Webhook URL: `http://localhost:5102/webhooks/payment-succeeded`
- Shared Secret: `shared-secret`
- Max Retries: 5
- Backoff: Exponential (2^attempt seconds)
