namespace ChallengeModak;

public interface ILogger
{
    void Error(string message);
}

public class ConsoleLogger : ILogger
{
    public void Error(string message) => Console.WriteLine("[ERROR] " + message);
}
