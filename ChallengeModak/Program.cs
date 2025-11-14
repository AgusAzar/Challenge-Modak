// See https://aka.ms/new-console-template for more information

using ChallengeModak;

RuleManager ruleManager = new RuleManager(new[]
    {
        new RateLimitRule("news", 1, TimeSpan.FromDays(1)),
        new RateLimitRule("marketing", 2, TimeSpan.FromHours(1)),
        new RateLimitRule("update", 2, TimeSpan.FromMinutes(1)),
        new RateLimitRule("status", 2, TimeSpan.FromMinutes(1))
    }
);


SessionManager sessionManager = new SessionManager(new Gateway(), ruleManager, new ConsoleLogger());

NotificationService service = new NotificationService(sessionManager);

service.Send("news", "user", "news 1");

service.Send("news", "user", "news 2");

service.Send("news", "user", "news 3");

service.Send("news", "another user", "news 1");

service.Send("update", "user", "update 1");