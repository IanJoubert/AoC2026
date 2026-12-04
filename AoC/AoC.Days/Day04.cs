using AoC.Common;

namespace AoC.Days
{
    public class Day04 : Day
    {
        private static List<string> ParseInput(List<string> lines)
        {
            if (lines[0].Contains("|"))
            {
                lines = lines.SelectMany(l => l.Split('|')).ToList();
            }

            return lines;
        }

        protected override void DoPart1(List<string> lines, out long val)
        {
            long count = 0l;

            var parsedlines = ParseInput(lines);

            count = GetValue(parsedlines);
            val = count;
        }

        private static long GetValue(List<string> lines)
        {
            var count = 0L;
            foreach (var line in lines)
            {
                var uniqueChars = line.Distinct().Where(c => c != '?');
                if(uniqueChars.Count() == 0)
                {
                    uniqueChars = new List<char> { 'b' };
                }
                var minimumRequired = uniqueChars.Count();
                

                while(minimumRequired <= line.Length) {
                    var testsets = GetCombinationsWithRepetition(string.Concat(uniqueChars), minimumRequired);
                    if(testsets.Any(testset => DoesMatch(line, testset)))
                    {
                        count += minimumRequired;
                        break;
                    }
                    minimumRequired++;
                }

            }
            return count;
        }

        public static bool DoesMatch(string line, string pattern)
        {
            while (pattern.Length < line.Length)
            {
                pattern += pattern;
            }

            for(int i = 0; i < line.Length; i++)
            {
                if (line[i] != '?' && line[i] != pattern[i])
                {
                    return false;
                }
            }
            return true;
        }


        public static IEnumerable<string> GetCombinationsWithRepetition(string chars, int length)
        {
            if (length == 1)
            {
                foreach (char c in chars)
                {
                    yield return c.ToString();
                }
            }
            else
            {
                foreach (char c in chars)
                {
                    foreach (string subCombo in GetCombinationsWithRepetition(chars, length - 1))
                    {
                        yield return c + subCombo;
                    }
                }
            }
        }


        protected override void DoPart2(List<string> lines, out long val)
        {
            long count = 0l;

            var parsedlines = ParseInput2(lines);

            count = GetValue(parsedlines);
            val = count;
        }

        private static List<string> ParseInput2(List<string> lines)
        {
            if (lines[0].Contains("|"))
            {
                lines = lines.SelectMany(l => l.Split('|')).ToList();
            }

            return new List<string> { string.Join("", lines) };
        }

    }
}
