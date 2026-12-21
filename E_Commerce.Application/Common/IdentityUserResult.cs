namespace E_Commerce.Application.Common
{
    public class IdentityUserResult
    {

        public string Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public IdentityUserResult(string id , string email , string displayName , string userName)
        {
            Id = id;
            Email = email;
            DisplayName = displayName;
            UserName = userName;
        }
    }
}
