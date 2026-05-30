namespace API_Cafe.Models
{
    // Models/User.cs
    public class User
    {
        public Guid UserId { get; set; }      // ✅ matches uniqueidentifier in DB

        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public Guid RoleId { get; set; }
    }
}

