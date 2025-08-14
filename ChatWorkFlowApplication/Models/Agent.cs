using static ChatWorkFlowApplication.Enum;

namespace ChatWorkFlowApplication.Models
{
    public class Agent
    {
        public Guid AgentId { get; set; }
        public string Name { get; set; }
        public Seniority Seniority { get; set; } // "Junior", "Mid-Level", "Senior", "Team Lead"
        public int Capacity { get; set; } // Number of concurrent chats the agent can handle
        public bool IsAvailable { get; set; } = true;
        public int CurrentChats { get; set; }
        public DateTime ShiftEnd { get; set; } // For managing shifts
    }

}
