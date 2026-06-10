namespace emp_mgt_sys.DTO
{
    public class UserDto
    {
        public record RegisterDto(string Username, string Password, string Role);
        public record LoginDto(string Username, string Password);
    }
}
