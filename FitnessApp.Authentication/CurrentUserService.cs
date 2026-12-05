using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
namespace FitnessApp.Authentication
{


    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid UserId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;

                var userIdClaim = user?.FindFirst(ClaimTypes.NameIdentifier)
                                 ?? user?.FindFirst("sub");

                if (userIdClaim is null ||
                    !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    throw new UnauthorizedAccessException("Invalid or missing user ID.");
                }

                return userId;
            }
        }
    }
}