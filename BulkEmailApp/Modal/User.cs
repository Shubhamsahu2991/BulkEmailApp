namespace BulkEmailApp.Modal
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string AppPassword { get; set; }
        public string? OtpCode { get; set; }
        public DateTime? OtpGeneratedAt { get; set; }
    }

   

}
