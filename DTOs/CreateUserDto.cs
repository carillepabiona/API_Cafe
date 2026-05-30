namespace API_Cafe.DTOs
{
    public class CreateUserDto
    {
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // optional
        public Guid RoleId { get; set; }
    }
}
