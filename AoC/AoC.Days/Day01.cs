using AoC.Common;

namespace AoC.Days
{
    public class Day01 : Day
    {
        private static Dictionary<long, long> ParseInput(List<string> lines)
        {
            var list = new Dictionary<long, long>();
            foreach (var item in lines)
            {
                var key = long.Parse(item);
                if (list.ContainsKey(key))
                {
                    list[key]++;
                }
                else
                {
                    list.Add(key, 1);
                }
            }
            return list;
        }

        protected override void DoPart1(List<string> lines, out long val)
        {
            long count = 0l;

            var instructions = ParseInput(lines);

            count = GetValue(instructions);
            val = count;
        }

        private static long GetValue(Dictionary<long, long> instruction)
        {
            var top3 = instruction.OrderByDescending(i => i.Value).Select(i => i.Key).Take(3);
            return top3.Aggregate(1l, (acc, x) => acc * x);
        }

        protected override void DoPart2(List<string> lines, out long val)
        {
            long count = 0l;

            var instructions = ParseInput(lines);

            count = GetValue2(instructions);
            val = count;
        }

        private static long GetValue2(Dictionary<long, long> instruction)
        {
            var top3 = instruction.OrderBy(i => i.Value).Select(i => i.Key).Take(3);
            return top3.Aggregate(1l, (acc, x) => acc * x);
        }
    }
}
