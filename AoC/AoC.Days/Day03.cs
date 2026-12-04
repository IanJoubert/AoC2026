using AoC.Common;

namespace AoC.Days
{
    public class Day03 : Day
    {
        private static char[,] ParseInput(List<string> lines)
        {
            if (lines[0].Contains("|"))
            {
                lines = lines.SelectMany(l => l.Split('|')).ToList();
            }

            var matrix = new char[lines.Count, lines[0].Length];
            for (int i = 0; i < lines.Count; i++)
            {
                for (int j = 0; j < lines[i].Length; j++)
                {
                    matrix[i, j] = lines[i][j];
                }
            }
            return matrix;
        }

        protected override void DoPart1(List<string> lines, out long val)
        {
            long count = 0l;

            var map = ParseInput(lines);

            count = GetValue(map);
            val = count;
        }

        private static long GetValue(char[,] map)
        {
            var count = 0L;
            for (var row = 0; row < map.GetLength(0); row++)
            {
                for (var col = 0; col < map.GetLength(1); col++)
                {
                    if (map[row, col] != '#')
                    {
                        continue;
                    }

                    var maxDistance = Math.Min(map.GetLength(0) - row - 1, map.GetLength(1) - col - 1);
                    for (var distance = 1; distance <= maxDistance; distance++)
                    {
                        if (MakesPerfectSquare(map, row, col, distance))
                        {
                            count++;
                        }
                    }
                }
            }

            return count;
        }

        private static bool MakesPerfectSquare(char[,] map, int row, int col, int distance)
        {
            return map[row, col + distance] == '#'
                && map[row + distance, col] == '#'
                && map[row + distance, col + distance] == '#';
        }

        protected override void DoPart2(List<string> lines, out long val)
        {
            long count = 0l;

            var map = ParseInput(lines);

            count = GetValue2(map);
            val = count;
        }

        private static long GetValue2(char[,] map)
        {
            var rows = map.GetLength(0);
            var cols = map.GetLength(1);
            var count = 0L;

            for (var row = 0; row < rows; row++)
            {
                for (var col = 0; col < cols; col++)
                {
                    if (map[row, col] != '#')
                    {
                        continue;
                    }

                    var anchor = row * cols + col;
                    for (var rowOffset = -(rows - 1); rowOffset < rows; rowOffset++)
                    {
                        for (var colOffset = -(cols - 1); colOffset < cols; colOffset++)
                        {
                            if (rowOffset == 0 && colOffset == 0)
                            {
                                continue;
                            }

                            var firstCornerRow = row + rowOffset;
                            var firstCornerCol = col + colOffset;
                            var secondCornerRow = row - colOffset;
                            var secondCornerCol = col + rowOffset;
                            var oppositeCornerRow = row + rowOffset - colOffset;
                            var oppositeCornerCol = col + colOffset + rowOffset;

                            if (!IsFilled(firstCornerRow, firstCornerCol)
                                || !IsFilled(secondCornerRow, secondCornerCol)
                                || !IsFilled(oppositeCornerRow, oppositeCornerCol))
                            {
                                continue;
                            }

                            if (anchor < firstCornerRow * cols + firstCornerCol
                                && anchor < secondCornerRow * cols + secondCornerCol
                                && anchor < oppositeCornerRow * cols + oppositeCornerCol)
                            {
                                count++;
                            }
                        }
                    }
                }
            }

            return count;

            bool IsFilled(int row, int col)
            {
                return row >= 0 && row < rows
                    && col >= 0 && col < cols
                    && map[row, col] == '#';
            }
        }
    }
}
