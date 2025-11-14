namespace ChallengeModak;

public class NotificationSession
{
    private DateTime? _startTime;
    private RateLimitRule _rule;
    private string _userId;
    private string _type;
    private int _currentCount;
    private Gateway _gateway;
    private readonly ILogger _logger;

    public NotificationSession(RateLimitRule rule, string userId, string type, Gateway gateway, ILogger logger)
    {
        _rule = rule;
        _userId = userId;
        _type = type;
        _gateway = gateway;
        _logger = logger;
        _currentCount = 0;
    }

    public void Send(string message)
    {
        bool allowed = false;
        lock ($"{_userId}:{_type}")
        {
            DateTime now = DateTime.UtcNow;
            if (_startTime + _rule.Window > now)
            {
                _startTime = now;
                _currentCount = 0;
            }

            if (_currentCount < _rule.MaxRequests)
            {
                _currentCount += 1;
                allowed = true;
            }
        }

        if (allowed)
        {
            _gateway.Send(_userId, message);
        }
        else
        {
            _logger.Error($"Notification of type {_type} for client{_userId} at {DateTime.UtcNow} not allowed");
        }
    }
}