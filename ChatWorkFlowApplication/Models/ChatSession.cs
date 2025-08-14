namespace ChatWorkFlowApplication.Models
{
    public class ChatSession
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SessionId { get; set; }
        public string ActorId { get; set; }
        public string Status { get; set; } // "Pending", "Active", "Closed"
        public Agent AssignedAgent { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastPolledAt { get; set; }= DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
