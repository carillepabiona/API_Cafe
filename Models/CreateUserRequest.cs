namespace API_Cafe.Models
{
    public class CreateUserRequest
    {
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";

        public Guid RoleId { get; set; }
    }
}
