namespace WebApplication1.DTOs
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string GithubLink { get; set; } = null!;
        public string RoleName { get; set; } = null!;
    }

    public class CreateUserDTO
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string GithubLink { get; set; } = null!;
        public int RoleId { get; set; }
    }

    public class UpdateUserDTO
    {
        public string? Phone { get; set; }
        public string? GithubLink { get; set; }
    }
}