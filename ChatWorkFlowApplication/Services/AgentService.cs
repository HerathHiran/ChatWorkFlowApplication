using ChatWorkFlowApplication.IServices;
using ChatWorkFlowApplication.Models;

namespace ChatWorkFlowApplication.Services
{
    public class AgentService : IAgentService
    {
        private readonly List<Agent> _agents;

        public AgentService()
        {
            _agents = ShiftManager.GetTeamForShift(); 
        }

        public async Task<Agent> GetNextAvailableAgent()
        {
            int juniorAgentCount = 0;
            int midLevelAgentCount =0;
            int seniorAgentCount = 0;
            int teamLeadAgentCount = 0;

                juniorAgentCount = _agents.Count(a => a.Seniority == Enum.Seniority.Junior);
                midLevelAgentCount = _agents.Count(a => a.Seniority == Enum.Seniority.MidLevel);
                seniorAgentCount = _agents.Count(a => a.Seniority == Enum.Seniority.Senior);
                teamLeadAgentCount = _agents.Count(a => a.Seniority == Enum.Seniority.TeamLead);
            
            return _agents.FirstOrDefault(a => a.IsAvailable);
        }

        public async Task UpdateAgent(Agent agent)
        {
            var existingAgent = _agents.FirstOrDefault(a => a.AgentId == agent.AgentId);
            if (existingAgent != null)
            {
                existingAgent.IsAvailable = agent.IsAvailable;
            }
        }
    }

}
