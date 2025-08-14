using ChatWorkFlowApplication.Models;

namespace ChatWorkFlowApplication
{
    internal class ChatQueueManager
    {
        private readonly Queue<ChatSession> _queue = new();
        private readonly int _maxQueueLength;
        private readonly List<Agent> _agents;
        private readonly int _capacity;
        private readonly int _overFlowTeamCapacity;

        public ChatQueueManager(List<Agent> agents)
        {
            _agents = agents;
            _capacity = CapacityCalculator.GetTeamCapacity(agents);
            _maxQueueLength = (int)Math.Floor(_capacity * 1.5);
        }

        public bool TryAddChat(ChatSession chat)
        {
            if (_queue.Count >= _maxQueueLength)
                return false;

            _queue.Enqueue(chat);
            return true;
        }

        public ChatSession DequeueChat() => _queue.Count > 0 ? _queue.Dequeue() : null;

        public void MonitorQueue()
        {
            foreach (var chat in _queue.ToList())
            {
                if ((DateTime.UtcNow - chat.LastPolledAt).TotalSeconds > 3)
                {
                    chat.IsActive = false;
                }
            }
        }

        public int GetQueueCount() => _queue.Count;

        public int GetMaxQueueLength() => _maxQueueLength;
        public int GetCapacity() => _capacity;
    }
}
