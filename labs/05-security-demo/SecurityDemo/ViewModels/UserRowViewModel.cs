namespace SecurityDemo.ViewModels;

public class UserRowViewModel
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public IList<string> Roles { get; set; } = new List<string>();
}
