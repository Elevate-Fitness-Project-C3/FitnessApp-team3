using System;
using System.Collections.Generic;
using System.Text;

namespace FitnessApp.Authentication
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }
    }
}
