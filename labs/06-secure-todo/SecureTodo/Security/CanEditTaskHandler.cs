using Microsoft.AspNetCore.Authorization;
using SecureTodo.Models;

namespace SecureTodo.Security;

/// <summary>
/// Редактировать/удалять можно свои задачи; админ — любые.
/// </summary>
public class CanEditTaskHandler : AuthorizationHandler<CanEditTaskRequirement, TaskItem>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CanEditTaskRequirement requirement,
        TaskItem resource)
    {
        var userId = context.User.GetUserId();

        if (context.User.IsInRole("Admin") ||
            (userId != null && resource.UserId == userId))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
