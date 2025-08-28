namespace BulkEmailApp.Modal
{
    public class EmailLog
    {
        public int Id { get; set; }
        public string SenderEmail { get; set; }
        public string Recipients { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
