using ChatWorkFlowApplication.Models;

namespace ChatWorkFlowApplication.IServices
{
    public interface IChatService
    {
        Task<ChatSession> CreateChatSession(string actorId);
        Task<ChatSession> PollSession(Guid sessionId);
        //Task<QueueStatus> GetQueueStatus();
        Task AssignChatToAgent(ChatSession session);
    }
}
