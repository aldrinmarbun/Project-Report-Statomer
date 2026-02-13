using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    public bool IsApproved { get; set; } = false; // default to not approved
    public string Note {get; set;} = "Default Note";
}
