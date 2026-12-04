using AoC.Days;

namespace AoC.Days.Tests
{
    public class Day03Tests
    {
        [Theory]
        [InlineData("#...#|.....|.....|.....|#...#", 1)]
        [InlineData(".#..#|.....|.....|.#..#|.....", 1)]
        [InlineData(".....|.....|.##..|.##..|.....", 1)]
        [InlineData("#.###|.##.#|##.##|.#.#.|.##.#", 1)]
        [InlineData("#..#|.##.|.##.|#..#", 2)]
        [InlineData("#...#|.....|..#.#|.....|#.#.#", 2)]
        [InlineData("#...#..|.......|..#...#|.......|#...#..|.......|..#...#", 2)]
        [InlineData(".##..|.##.#|.....|#.##.|..##.", 2)]
        [InlineData("#.#.#|.....|#.#.#|.....|#.#.#", 5)]
        [InlineData("#####|#####|#####|#####|#####", 30)]
        public void Part1(string input, long expected)
        {
            var actual = new Day03().Part1([input]);

            Assert.Equal(expected.ToString(), actual);
        }


        [Theory]
        [InlineData("#...#|.....|.....|.....|#...#", 1)]
        [InlineData(".#...|....#|.....|#....|...#.", 1)]
        [InlineData("..#..|.....|#...#|.....|..#..", 1)]
        [InlineData("....#..|.......|#......|.......|......#|.......|..#....", 1)]
        [InlineData("#..#..#|.......|.......|#..#..#|.......|.......|#..#..#", 6)]
        [InlineData("..#....|....#..|.#....#|...#...|#....#.|..#....|....#..", 6)]
        [InlineData("#.###|.##.#|##.##|.#.#.|.##.#", 5)]
        [InlineData("#######|#######|#######|#######|#######|#######|#######", 196)]
        public void Part2(string input, long expected)
        {
            var actual = new Day03().Part2([input]);

            Assert.Equal(expected.ToString(), actual);
        }
    }
}
