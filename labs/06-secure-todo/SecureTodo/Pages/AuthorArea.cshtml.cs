using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SecureTodo.Pages;

[Authorize(Roles = "Author")]
public class AuthorAreaModel : PageModel
{
    public void OnGet() { }
}
