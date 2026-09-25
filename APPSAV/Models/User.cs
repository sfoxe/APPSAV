namespace APPSAV.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? PasswordHash { get; set; }
        public string? Salt { get; set; }
        public int Role { get; set; } // 0 client, 1 admin, 2 superadmin
        public string? Specialization { get; set; }
        public bool IsActive { get; set; }
    }
}
