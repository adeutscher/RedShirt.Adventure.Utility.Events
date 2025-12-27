namespace RedShirt.Example.EventsUser.Services;

public interface IExampleService
{
    Task PrintAsync(CancellationToken cancellationToken = default);
}

public class ExampleService : IExampleService
{
    public Task PrintAsync(CancellationToken cancellationToken = default)
    {
        return Console.Out.WriteLineAsync("Hello World from ExampleService");
    }
}