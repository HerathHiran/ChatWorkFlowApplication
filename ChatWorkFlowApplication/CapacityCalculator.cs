
using ChatWorkFlowApplication.Models;
using static ChatWorkFlowApplication.Enum;

namespace ChatWorkFlowApplication
{
    internal static class CapacityCalculator
    {
        private static readonly Dictionary<Seniority, double> Multipliers = new()
        {
            { Seniority.Junior, 0.4 },
            { Seniority.MidLevel, 0.6 },
            { Seniority.Senior, 0.8 },
            { Seniority.TeamLead, 0.5 }
        };

        public static int GetTeamCapacity(List<Agent> team, int maxConcurrency = 10)
        {
            double total = 0;
            foreach (var agent in team)
            {
                total += maxConcurrency * Multipliers[agent.Seniority];
            }
            return (int)Math.Floor(total);
        }
    }
}
