using AoC.Days;

namespace AoC.Days.Tests
{
    public class Day02Tests
    {
        [Theory]
        [InlineData("obbvb", 16)]
        [InlineData("roygbv", 11)]
        [InlineData("vbgyor", 30)]
        [InlineData("vvvvvv", 35)]
        public void Part1CalculatesTotalTravelDistance(string program, long expected)
        {
            var actual = new Day02().Part1([program]);

            Assert.Equal(expected.ToString(), actual);
        }


        [Theory]
        [InlineData("rybryb", 32)]
        [InlineData("vrvbvg", 33)]
        [InlineData("groovyyoyo", 55)]
        [InlineData("roygbvroygbvroygbv", 103)]
        public void Part2CalculatesTotalTravelDistance(string program, long expected)
        {
            var actual = new Day02().Part2([program]);

            Assert.Equal(expected.ToString(), actual);
        }
    }
}
