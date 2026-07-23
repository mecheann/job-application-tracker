namespace Mnm.Jat.Domain
{
    public class JobApplication
    {
        public Guid Id { get; set; }
        public string CompanyName { get; set; }
        public string Position { get; set; }
        public string Notes { get; set; }
        public ApplicationStatus Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}
