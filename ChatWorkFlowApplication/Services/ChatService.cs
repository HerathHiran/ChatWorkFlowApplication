using ChatWorkFlowApplication.IServices;
using ChatWorkFlowApplication.Models;

namespace ChatWorkFlowApplication.Services
{
    public class ChatService : IChatService
    {
        private readonly IAgentService _agentService;
        private readonly IQueueService _queueService;

        public ChatService(IAgentService agentService, IQueueService queueService)
        {
            _agentService = agentService;
            _queueService = queueService;
        }

        public async Task<ChatSession> CreateChatSession(string actorId)
        {
            var agents = ShiftManager.GetTeamForShift();
            var overFlowTeam = ShiftManager.GetOverflowTeam();
            var queueManager = new ChatQueueManager(agents);
            // Check if queue is full
            var queueStatus = await _queueService.GetQueueStatus(queueManager.GetCapacity(), queueManager.GetMaxQueueLength(), overFlowTeam.Count);
            if (queueStatus.CurrentQueueSize >= queueStatus.MaxQueueSize)
            {
                return null;
            }

            // Create session
            var session = new ChatSession
            {
                SessionId = Guid.NewGuid(),
                ActorId = actorId,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            // Add session to queue
            await _queueService.AddSessionToQueue(session, queueStatus.MaxQueueSize);

            // Return session object
            return session;
        }

        public async Task<ChatSession> PollSession(Guid sessionId)
        {
            // Polling logic
            var session = await _queueService.GetSessionById(sessionId);
            if (session == null || session.LastPolledAt.AddSeconds(3) < DateTime.Now)
            {
                session.IsActive = false;
                return null; // Mark session as inactive
            }

            session.LastPolledAt = DateTime.Now;
            await _queueService.UpdateSession(session);

            return session;
        }

        public async Task AssignChatToAgent(ChatSession session)
        {

            var availableAgent = await _agentService.GetNextAvailableAgent();
            if (availableAgent == null)
            {
                // Refuse session if no agent is available
                return;
            }

            session.Status = "Active";
            await _queueService.UpdateSession(session);

            // Assign session to agent
            availableAgent.IsAvailable = false;
            await _agentService.UpdateAgent(availableAgent);
        }
    }
}
