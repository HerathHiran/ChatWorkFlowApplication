using System.Collections.Generic;
using ChatWorkFlowApplication.Models;
using static ChatWorkFlowApplication.Enum;

namespace ChatWorkFlowApplication
{
    internal static class ShiftManager
    {
        public static List<Agent> GetTeamForShift()
        {
            char shift = GetShiftForCurrentTime();
            return shift switch
            {
                'A' => new List<Agent> {
                    new Agent { Name = "Lead1", Seniority = Seniority.TeamLead },
                    new Agent { Name = "Mid1", Seniority = Seniority.MidLevel },
                    new Agent { Name = "Mid2", Seniority = Seniority.MidLevel },
                    new Agent { Name = "Junior1", Seniority = Seniority.Junior }
                },
                'B' => new List<Agent> {
                    new Agent { Name = "Senior1", Seniority = Seniority.Senior },
                    new Agent { Name = "Mid3", Seniority = Seniority.MidLevel },
                    new Agent { Name = "Junior2", Seniority = Seniority.Junior },
                    new Agent { Name = "Junior3", Seniority = Seniority.Junior }
                },
                'C' => new List<Agent> {
                    new Agent { Name = "Mid4", Seniority = Seniority.MidLevel },
                    new Agent { Name = "Mid5", Seniority = Seniority.MidLevel }
                },
                _ => new List<Agent>()
            };
        }

        public static List<Agent> GetOverflowTeam()
        {
            char shift = GetShiftForCurrentTime();
            return shift switch
            {
                'A' => Enumerable.Range(1, 6)
                    .Select(i => new Agent { Name = $"Overflow{i}", Seniority = Seniority.Junior })
                    .ToList(),
                _ => new List<Agent>()
            };
        }



        private static char GetShiftForCurrentTime()
        {
            DateTime currentTime = DateTime.Now;
            int currentHour = currentTime.Hour;

            // Define the shift start hours (using 24-hour format)
            int ShiftAstartHour = 8;
            int ShiftBstartHour = 16;
            int ShiftCstartHour = 24;

            // Check if the current hour is within the desired range
            if (currentHour >= ShiftAstartHour && currentHour < ShiftBstartHour)
            {
                return 'A';
            }
            else if (currentHour >= ShiftBstartHour && currentHour < ShiftCstartHour)
            {
                return 'B';
            }
            else
            {
                return 'C';
            }
        }
    }
}
