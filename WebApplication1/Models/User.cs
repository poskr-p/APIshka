namespace WebApplication1.Models
{
    public class User
    {
        public int Id { get; set; }
        public string name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;

        public string GithubLinq { get; set; }


        public int RoleId { get; set; }
        public Role Role { get; set; }
    }
}
