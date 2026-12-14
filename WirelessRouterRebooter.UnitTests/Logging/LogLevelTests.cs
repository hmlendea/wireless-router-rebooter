using NUnit.Framework;

using NuciLog.Core;

namespace WirelessRouterRebooter.UnitTests.Logging
{
    [TestFixture]
    public sealed class LogLevelTests
    {
        [TestCase(LogLevel.Verbose, "Verbose")]
        [TestCase(LogLevel.Debug, "Debug")]
        [TestCase(LogLevel.Info, "Info")]
        [TestCase(LogLevel.Warn, "Warn")]
        [TestCase(LogLevel.Error, "Error")]
        [TestCase(LogLevel.Fatal, "Fatal")]
        public void GivenLevel_WhenRendered_ThenNameIsRetained(LogLevel level, string expectedName)
        {
            Assert.That(level.ToString(), Is.EqualTo(expectedName));
        }

        [TestCase(LogLevel.Fatal, 0)]
        [TestCase(LogLevel.Error, 1)]
        [TestCase(LogLevel.Warn, 2)]
        [TestCase(LogLevel.Info, 3)]
        [TestCase(LogLevel.Debug, 4)]
        [TestCase(LogLevel.Verbose, 5)]
        public void GivenLevel_WhenCastToInt_ThenOrderingIsMonotonic(LogLevel level, int expectedValue)
        {
            Assert.That((int)level, Is.EqualTo(expectedValue));
        }

        [Test]
        public void GivenLevels_WhenSorted_ThenSeverityIncreases()
        {
            Assert.That(LogLevel.Fatal < LogLevel.Error, Is.True);
            Assert.That(LogLevel.Error < LogLevel.Warn, Is.True);
            Assert.That(LogLevel.Warn < LogLevel.Info, Is.True);
            Assert.That(LogLevel.Info < LogLevel.Debug, Is.True);
            Assert.That(LogLevel.Debug < LogLevel.Verbose, Is.True);
        }

        [TestCase("Verbose")]
        [TestCase("Debug")]
        [TestCase("Info")]
        [TestCase("Warn")]
        [TestCase("Error")]
        [TestCase("Fatal")]
        public void GivenName_WhenParsed_ThenLevelRoundTrips(string name)
        {
            Assert.That(System.Enum.Parse<LogLevel>(name).ToString(), Is.EqualTo(name));
        }

        [Test]
        public void GivenUndefinedValue_WhenRendered_ThenNumericFormIsProduced()
        {
            Assert.That(((LogLevel)999).ToString(), Is.EqualTo("999"));
        }
    }
}
