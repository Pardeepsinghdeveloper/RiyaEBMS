public interface ITokenService
{
    string CreateAccessToken(User user, IEnumerable<System.Security.Claims.Claim> additionalClaims, out DateTime expires);
    RefreshToken CreateRefreshToken();
}
