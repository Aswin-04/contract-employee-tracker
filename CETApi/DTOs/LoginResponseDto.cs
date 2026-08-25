namespace CETApi.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public UserProfileResponseDto User { get; set; } = null!;
    }
}
