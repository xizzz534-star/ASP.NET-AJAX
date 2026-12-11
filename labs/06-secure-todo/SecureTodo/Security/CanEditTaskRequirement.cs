using Microsoft.AspNetCore.Authorization;

namespace SecureTodo.Security;

public class CanEditTaskRequirement : IAuthorizationRequirement
{
}
