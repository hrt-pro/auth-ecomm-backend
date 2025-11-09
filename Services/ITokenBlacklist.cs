namespace EcommerceAPI.Services
{
    public interface ITokenBlacklist
    {
        void RevokeToken(string jti, DateTime expiresAt);
        bool IsTokenRevoked(string jti);
    }
}
