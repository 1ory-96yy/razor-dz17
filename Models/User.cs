namespace WebApplication12.Models
{
    public class Role
    {
        public string Name { get; set; } = string.Empty;
    }

    public class Address
    {
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public Address Address { get; set; } = new Address();
        public List<Role> Roles { get; set; } = new();
    }
}