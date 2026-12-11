using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SecurityDemo.Models;

namespace SecurityDemo.Authorization;

// Resource-based authorization: решение зависит от пользователя И от конкретной задачи
public class CanEditTaskHandler : AuthorizationHandler<CanEditTaskRequirement, TaskItem>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CanEditTaskRequirement requirement,
        TaskItem task)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Задача принадлежит пользователю ИЛИ он админ
        if (task.UserId == userId || context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
