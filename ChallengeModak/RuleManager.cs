namespace ChallengeModak;

public class RuleManager
{
    private Dictionary<string, RateLimitRule> _rules;

    public RuleManager(IEnumerable<RateLimitRule> rules)
    {
        _rules = rules.ToDictionary(r => r.Type, r => r);
    }

    public RateLimitRule GetRule(string type)
    {
        return _rules.TryGetValue(type, out var rule) ? rule : throw new KeyNotFoundException($"Rule {type} not found");
    }
}