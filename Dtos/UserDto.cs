namespace WebApplication12.Dtos
{
    public class AddressDto
    {
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
    }

    public class UserDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public AddressDto Address { get; set; } = new AddressDto();
        public List<string> Roles { get; set; } = new();
    }
}