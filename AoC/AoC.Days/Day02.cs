using AoC.Common;

namespace AoC.Days
{
    public class Day02 : Day
    {
        private const string WaypointPattern = "roygbv";

        protected override void DoPart1(List<string> lines, out long val)
        {
            var position = 0;
            long distance = 0;

            foreach (var instruction in lines.SelectMany(line => line.Trim()))
            {
                var nextPosition = WaypointPattern.IndexOf(instruction);
                if (nextPosition < 0)
                {
                    throw new ArgumentException($"Invalid waypoint instruction: '{instruction}'.", nameof(lines));
                }

                var steps = (nextPosition - position + WaypointPattern.Length) % WaypointPattern.Length;
                if (steps == 0)
                {
                    steps = WaypointPattern.Length;
                }

                distance += steps;
                position = nextPosition;
            }

            val = distance;
        }

        protected override void DoPart2(List<string> lines, out long val)
        {
            var remaining = new int[WaypointPattern.Length];
            foreach (var instruction in lines.SelectMany(line => line.Trim()))
            {
                var instructionPosition = WaypointPattern.IndexOf(instruction);
                if (instructionPosition < 0)
                {
                    throw new ArgumentException($"Invalid waypoint instruction: '{instruction}'.", nameof(lines));
                }

                remaining[instructionPosition]++;
            }

            var position = 0;
            long distance = 0;
            var instructionsLeft = remaining.Sum();

            while (instructionsLeft > 0)
            {
                var bestPosition = -1;
                var furthestDistance = 0;

                for (var candidate = 0; candidate < remaining.Length; candidate++)
                {
                    if (remaining[candidate] == 0)
                    {
                        continue;
                    }

                    var candidateDistance = (candidate - position + WaypointPattern.Length) % WaypointPattern.Length;
                    if (candidateDistance == 0)
                    {
                        candidateDistance = WaypointPattern.Length;
                    }

                    if (candidateDistance > furthestDistance)
                    {
                        furthestDistance = candidateDistance;
                        bestPosition = candidate;
                    }
                }

                distance += furthestDistance;
                position = bestPosition;
                remaining[bestPosition]--;
                instructionsLeft--;
            }

            val = distance;
        }
    }
}
