Catalog exposes products → consumed by Basket.

Basket stores items in Redis → user checks out.

Ordering receives checkout event → creates order using CQRS.

Outbox Pattern ensures order event is published reliably.

Saga Orchestrator coordinates Payment.

If success ✅ → Order Confirmed.

If failure ❌ → Compensation triggered (rollback).

RabbitMQ transports events like OrderStarted, PaymentSucceeded, PaymentFailed.

Identity Service secures APIs with JWT.

Angular Frontend provides seamless end-to-end shopping experience.

