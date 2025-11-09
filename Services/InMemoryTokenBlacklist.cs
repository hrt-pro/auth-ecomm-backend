using System.Collections.Concurrent;

namespace EcommerceAPI.Services
{
    // Simple in-memory blacklist. Not suitable for multi-instance production.
    public class InMemoryTokenBlacklist : ITokenBlacklist
    {
        private readonly ConcurrentDictionary<string, DateTime> _revoked = new();

        public void RevokeToken(string jti, DateTime expiresAt)
        {
            _revoked[jti] = expiresAt;
        }

        public bool IsTokenRevoked(string jti)
        {
            if (string.IsNullOrEmpty(jti)) return false;

            if (_revoked.TryGetValue(jti, out var expiresAt))
            {
                if (expiresAt < DateTime.UtcNow)
                {
                    // expired entry - remove it
                    _revoked.TryRemove(jti, out _);
                    return false;
                }

                return true;
            }

            return false;
        }
    }
}
