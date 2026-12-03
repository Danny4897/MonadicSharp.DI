---
layout: home

hero:
  name: "MonadicSharp.DI"
  text: "Functional mediator for .NET"
  tagline: "CQRS aligned with MonadicSharp primitives. Handlers return Result<T> — not exceptions. Pipeline behaviors that compose cleanly."
  actions:
    - theme: brand
      text: Get Started
      link: /getting-started
    - theme: alt
      text: CQRS Pattern
      link: /cqrs
    - theme: alt
      text: GitHub
      link: https://github.com/Danny4897/MonadicSharp.DI

features:
  - icon: 📋
    title: Query Handlers
    details: IQueryHandler<TQuery, TResult> returns Result<TResult>. Queries that can fail do so explicitly — no null returns, no thrown InvalidOperationException.
    link: /api/query-handler
    linkText: Query handler docs

  - icon: ✏️
    title: Command Handlers
    details: ICommandHandler<TCommand, TResult> for write operations. Commands compose with validation pipeline behaviors before execution.
    link: /api/command-handler
    linkText: Command handler docs

  - icon: 🔗
    title: Pipeline Behaviors
    details: Cross-cutting concerns (validation, logging, caching, authorization) as composable IPipelineBehavior<TRequest, TResult> — applied in declaration order.
    link: /pipeline-behaviors
    linkText: Pipeline behaviors

  - icon: 📢
    title: Notifications (Pub/Sub)
    details: INotification for fire-and-forget events. Multiple handlers per notification, no coupling between publishers and subscribers.
    link: /api/notification
    linkText: Notifications docs

  - icon: 💉
    title: DI-first
    details: Works out of the box with Microsoft.Extensions.DependencyInjection. Handlers are discovered and registered automatically — no manual mapping required.
    link: /getting-started
    linkText: Setup guide

  - icon: 🪶
    title: Zero overhead
    details: Standalone mode with no DI container required. Single assembly, no reflection at request time, no code generation — just an interface and a dispatcher.
---

<div class="vp-doc" style="max-width: 1152px; margin: 0 auto; padding: 0 clamp(24px, 5vw, 64px) 48px;">

## What's new in v1.2.0

- Adds .NET 10 and .NET 11 targets alongside .NET 8, replacing the .NET 6 target.
- Fixes dispatch for request handlers, pipeline behaviors and notification handlers that implement their interfaces explicitly.
- Updates the MonadicSharp dependency to 1.6.0 and aligns DI abstractions with each target.

[GitHub release](https://github.com/Danny4897/MonadicSharp.DI/releases/tag/v1.2.0) · [NuGet](https://www.nuget.org/packages/MonadicSharp.DI/1.2.0) · [MonadicSharp Core](https://danny4897.github.io/MonadicSharp/)

</div>
