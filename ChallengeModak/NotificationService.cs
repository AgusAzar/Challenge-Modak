namespace ChallengeModak;

public interface INotificationService
{
    void Send(string type, string userId, string message);
}

public class NotificationService : INotificationService
{
    private SessionManager _sessionManager;
    public NotificationService(SessionManager sessionManager)
    {
        _sessionManager = sessionManager;
    }


    public void Send(string type, string userId, string message)
    {
        _sessionManager.GetSession(type,userId).Send(message);
    }
}