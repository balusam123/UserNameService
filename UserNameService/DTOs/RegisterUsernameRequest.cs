namespace UserNameService.DTOs
{
    public class RegisterUsernameRequest
    {
        public Guid AccountId { get; set; }
        public string Username { get; set; } = null!;
    }
}
