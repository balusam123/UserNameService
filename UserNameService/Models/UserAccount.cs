namespace UserNameService.Models
{
    public class UserAccount
    {
        public Guid AccountId { get; set; }
        public string Username { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
