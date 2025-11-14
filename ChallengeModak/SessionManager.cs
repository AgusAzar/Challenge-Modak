namespace ChallengeModak;

public class SessionManager
{
    private Gateway _gateway;
    private RuleManager _ruleManager;
    private Dictionary<(string, string), NotificationSession> _sessions;
    private ILogger _logger;

    public SessionManager(Gateway gateway, RuleManager ruleManager, ILogger logger)
    {
        _gateway = gateway;
        _ruleManager = ruleManager;
        _logger = logger;
        _sessions = new Dictionary<(string, string), NotificationSession>();
    }

    public NotificationSession GetSession(string type, string userId)
    {
        var key = (type, userId);
        lock (key.ToString())
        {
            if (!_sessions.ContainsKey(key))
            {
                _sessions[key] = new NotificationSession(_ruleManager.GetRule(type), userId, type, _gateway, _logger);
            }
        }

        return _sessions[key];
    }
}