using System.Collections.Concurrent;

namespace Kappahl.Api.Services;

// Tak för inloggningsförsök.
// Efter 5 misslyckade försök spärras e-postadressen i 15 minuter.
public class LoginAttemptService(TimeProvider time)
{
    public const int MaxAttempts = 5;
    public static readonly TimeSpan LockoutTime = TimeSpan.FromMinutes(15);

    private record Entry(int Count, DateTimeOffset? LockedUntil);
    private readonly ConcurrentDictionary<string, Entry> _attempts = new();

    private static string Key(string email) => email.Trim().ToLowerInvariant();

    public bool IsLocked(string email)
    {
        if (_attempts.TryGetValue(Key(email), out var entry) && entry.LockedUntil is { } until)
        {
            if (until > time.GetUtcNow()) return true;
            _attempts.TryRemove(Key(email), out _);   // spärren har gått ut
        }
        return false;
    }

    public void RegisterFailure(string email) 
    {
        _attempts.AddOrUpdate(Key(email),
            _ => new Entry(1, null),
            (_, e) => e.Count + 1 >= MaxAttempts
                ? new Entry(e.Count + 1, time.GetUtcNow().Add(LockoutTime))
                : new Entry(e.Count + 1, null));
    }

    public void Reset(string email) => _attempts.TryRemove(Key(email), out _);
}