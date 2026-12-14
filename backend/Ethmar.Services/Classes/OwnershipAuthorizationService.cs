using Ethmar.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Ethmar.Services.Classes
{
    public class OwnershipAuthorizationService : IOwnershipAuthorizationService
    {
        private readonly IAuthorizationService _authorizationService;

        public OwnershipAuthorizationService(IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }
        public async Task<bool> IsOwnerAsync(
        ClaimsPrincipal user,
        int resourceId)
        {
            var result = await _authorizationService.AuthorizeAsync(
                user,
                resourceId,
                "UserOwner");

            return result.Succeeded;
        }
    }
}
