using ChatWorkFlowApplication.IServices;
using ChatWorkFlowApplication.Models;

namespace ChatWorkFlowApplication.Services
{
    public class QueueService : IQueueService
    {
        private readonly List<ChatSession> _sessionQueue = new List<ChatSession>();

        public async Task AddSessionToQueue(ChatSession session, int maxQueueSize)
        {
            if (_sessionQueue.Count < maxQueueSize)
            {
                _sessionQueue.Add(session);
            }
        }

        public async Task<ChatSession> GetSessionById(Guid sessionId)
        {
            return _sessionQueue.FirstOrDefault(s => s.SessionId == sessionId);
        }

        public async Task<QueueStatus> GetQueueStatus(int capacity, int maxQueryLength, int overFowCount)
        {
            return new QueueStatus
            {
                Capacity = capacity,
                MaxQueueSize = maxQueryLength,
                CurrentQueueSize = _sessionQueue.Count,
                IsOverflowEnabled = overFowCount > 0 ? true : false
            };
        }

        public async Task UpdateSession(ChatSession session)
        {
            var existingSession = _sessionQueue.FirstOrDefault(s => s.SessionId == session.SessionId);
            if (existingSession != null)
            {
                _sessionQueue.Remove(existingSession);
                _sessionQueue.Add(session);
            }
        }
    }

}
