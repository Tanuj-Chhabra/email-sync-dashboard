namespace Emailsync.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Passwordhash { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<MigrationJob> Jobs { get; set; }
    }
    public class MigrationJob
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string SourceMailbox { get; set; }
        public string TargetMailbox { get; set; }
        public int TotalItems { get; set; }
        public int MigratedItems { get; set; }
        public DateTime CreatedAt { get; set; }
        public JobStatus status { get; set; }
    }
    public enum JobStatus { Pending, Running, Done, Failed }
}
