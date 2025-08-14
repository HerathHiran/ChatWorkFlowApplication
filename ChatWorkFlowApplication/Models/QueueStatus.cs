namespace ChatWorkFlowApplication.Models
{
    public class QueueStatus
    {
        public int Capacity { get; set; }
        public int MaxQueueSize { get; set; }
        public int CurrentQueueSize { get; set; }
        public bool IsOverflowEnabled { get; set; }
    }
}
