namespace API_Cafe.Models
{
    // DTOs/UserDto.cs
    public class UserDto
    {
        public Guid UserId { get; set; }      // ✅ Guid, not int
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public Guid RoleId { get; set; }      // ADD THIS
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
