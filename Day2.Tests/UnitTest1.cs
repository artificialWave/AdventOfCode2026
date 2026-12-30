using Day2;

namespace Day2.Tests
{
    public class Tests
    {

        [TestCase("roygbv", 11)]
        [TestCase("vbgyor", 30)]
        [TestCase("vvvvvv", 35)]
        [TestCase("o", 1)]
        public void Test1(string input, int expected)
        {
            var result = Robot.PerformActions([..input]);
            Assert.AreEqual(expected, result);
        }

        [TestCase("vrvbvg", 33)]
        [TestCase("groovyyoyo", 55)]
        [TestCase("roygbvroygbvroygbv", 103)]
        [TestCase("o", 1)]
        public void Test2(string input, int expected)
        {
            var result = Robot.RearrangeAndPerformActions([..input]);
            Assert.AreEqual(expected, result);
        }
    }
}
