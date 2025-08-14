using ChatWorkFlowApplication.Models;

namespace ChatWorkFlowApplication.IServices
{
    public interface IAgentService
    {
        Task<Agent> GetNextAvailableAgent();
        Task UpdateAgent(Agent agent);
    }
}
