using ChatWorkFlowApplication.Models;

namespace ChatWorkFlowApplication.IServices
{
    public interface IQueueService
    {
        Task AddSessionToQueue(ChatSession session, int maxQueueSize);
        Task<ChatSession> GetSessionById(Guid sessionId);
        Task<QueueStatus> GetQueueStatus(int capacity, int maxQueryLength, int overFlowCount);
        Task UpdateSession(ChatSession session);
    }
}
