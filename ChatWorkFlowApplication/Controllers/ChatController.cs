using ChatWorkFlowApplication.IServices;
using ChatWorkFlowApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace ChatWorkFlowApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost("create-session")]
        public async Task<IActionResult> CreateSession([FromBody] string actorId)
        {
            var session = await _chatService.CreateChatSession(actorId);
            if (session == null)
            {
                return BadRequest("No agents available at the moment.");
            }
            return Ok(session);
        }


        [HttpPost("create-chat-session")]
        public async Task<IActionResult> CreateChatSession([FromBody] string actorId)
        {
            var agents = ShiftManager.GetTeamForShift();
            var queueManager = new ChatQueueManager(agents);
            var assigner = new ChatAssigner();

            Console.WriteLine($"Shift started with {agents.Count} agents.");

            // Simulate incoming chats
            for (int i = 0; i < 50; i++)
            {
                var chat = new ChatSession();
                if (!queueManager.TryAddChat(chat))
                {
                    Console.WriteLine($"Chat {chat.Id} refused - Queue Full");
                }
            }

            var currentCount = queueManager.GetQueueCount();
            string s = string.Empty;

            s=s+$"Queue size: {currentCount}";


            // Simulate assigning chats
            while (queueManager.GetQueueCount() > 0)
            {
                var chat = queueManager.DequeueChat();
                var agent = assigner.GetNextAvailableAgent(agents);

                if (agent != null)
                {
                    agent.CurrentChats++;
                    chat.AssignedAgent = agent;
                    s=s+Environment.NewLine+$"Assigned chat {chat.Id} to {agent.Name} ({agent.Seniority})";
                }
                else
                {
                    s=s+ Environment.NewLine + "No available agents at the moment.";
                }
            }
            return Ok(s);
        }
    }
}
