
using ChatWorkFlowApplication.Models;

namespace ChatWorkFlowApplication
{
    internal class ChatAssigner
    {
        private int _lastAssignedIndex = -1;

        public Agent GetNextAvailableAgent(List<Agent> agents)
        {
            var orderedAgents = agents
                .Where(a => a.IsAvailable && a.CurrentChats < 10)
                .OrderBy(a => a.Seniority)
                .ToList();

            if (!orderedAgents.Any()) return null;

            _lastAssignedIndex = (_lastAssignedIndex + 1) % orderedAgents.Count;
            return orderedAgents[_lastAssignedIndex];
        }
    }
}
