namespace ChallengeModak;

public class RateLimitRule
{
    public string Type { get; }
    public int MaxRequests { get; }
    public TimeSpan Window { get; }

    public RateLimitRule(string type, int maxRequests, TimeSpan window)
    {
        Type = type;
        MaxRequests = maxRequests;
        Window = window;
    }
}