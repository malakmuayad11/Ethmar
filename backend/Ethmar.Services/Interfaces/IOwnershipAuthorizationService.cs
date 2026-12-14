using System.Security.Claims;

namespace Ethmar.Services.Interfaces
{
    public interface IOwnershipAuthorizationService
    {
        public Task<bool> IsOwnerAsync(ClaimsPrincipal user, int resourceId);
    }
}
