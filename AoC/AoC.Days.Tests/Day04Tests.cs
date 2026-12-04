using AoC.Days;

namespace AoC.Days.Tests
{
    public class Day04Tests
    {
        [Theory]
        [InlineData("rgbrgbrgbr", 3)]
        [InlineData("?rv", 2)]
        [InlineData("o??v???y", 5)]
        [InlineData("??bg?v??", 4)]
        [InlineData("??b?????", 1)]
        [InlineData("???", 1)]
        [InlineData("rgbrgbrgbr|?rv|o??v???y|??bg?v??|??b?????|???", 16)]
        public void Part1(string input, long expected)
        {
            var actual = new Day04().Part1([input]);

            Assert.Equal(expected.ToString(), actual);
        }


        [Theory]
        [InlineData("rgbrgbrgbr", "rgb", true)]
        [InlineData("?rv", "vr", true)]
        [InlineData("o??v???y", "ovyvo", true)]
        public void DoesMatch(string input, string pattern, bool expected)
        {
            var actual = Day04.DoesMatch(input, pattern);

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("rgb", 3, 6)]
        [InlineData("rgb", 4, 36)]
        public void GetCombinationsWithRepetition(string chars, int length, int expected)
        {
            var actual = Day04.GetCombinationsWithRepetition(chars, length).ToList();

            Assert.Equal(expected, actual.Count);
        }

        [Theory]
        [InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", 16)]
        public void Part2(string input, long expected)
        {
            var actual = new Day04().Part2([input]);

            Assert.Equal(expected.ToString(), actual);
        }
    }
}
