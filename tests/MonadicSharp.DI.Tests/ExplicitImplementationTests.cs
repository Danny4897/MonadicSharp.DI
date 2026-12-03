using FluentAssertions;
using MonadicSharp;

namespace MonadicSharp.DI.Tests;

public sealed class ExplicitImplementationTests
{
    [Fact]
    public async Task Send_uses_explicit_handler_and_behavior()
    {
        var mediator = MonadicMediatorBuilder.Create()
            .AddHandler(new ExplicitPingHandler())
            .AddBehavior(new ExplicitPingBehavior())
            .Build();

        var result = await mediator.Send(new PingCommand("test"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("TEST");
    }

    [Fact]
    public async Task Publish_uses_explicit_notification_handler()
    {
        var handler = new ExplicitNotificationHandler();
        var mediator = MonadicMediatorBuilder.Create()
            .AddNotificationHandler(handler)
            .Build();

        await mediator.Publish(new UserRegistered("test@example.com"));

        handler.Email.Should().Be("test@example.com");
    }

    private sealed class ExplicitPingHandler : IRequestHandler<PingCommand, string>
    {
        Task<Result<string>> IRequestHandler<PingCommand, string>.Handle(PingCommand request, CancellationToken ct)
            => Task.FromResult(Result<string>.Success(request.Message));
    }

    private sealed class ExplicitPingBehavior : IPipelineBehavior<PingCommand, string>
    {
        async Task<Result<string>> IPipelineBehavior<PingCommand, string>.Handle(
            PingCommand request, CancellationToken ct, RequestHandlerDelegate<string> next)
            => (await next()).Map(value => value.ToUpperInvariant());
    }

    private sealed class ExplicitNotificationHandler : INotificationHandler<UserRegistered>
    {
        public string? Email { get; private set; }

        Task<Result<Unit>> INotificationHandler<UserRegistered>.Handle(UserRegistered notification, CancellationToken ct)
        {
            Email = notification.Email;
            return Task.FromResult(Result<Unit>.Success(Unit.Value));
        }
    }
}
