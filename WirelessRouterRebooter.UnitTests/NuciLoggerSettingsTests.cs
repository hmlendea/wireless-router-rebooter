using NUnit.Framework;

using NuciLog.Configuration;
using NuciLog.Core;

namespace WirelessRouterRebooter.UnitTests
{
    [TestFixture]
    public sealed class NuciLoggerSettingsTests
    {
        [TestCase(LogLevel.Verbose)]
        [TestCase(LogLevel.Debug)]
        [TestCase(LogLevel.Info)]
        [TestCase(LogLevel.Warn)]
        [TestCase(LogLevel.Error)]
        [TestCase(LogLevel.Fatal)]
        public void GivenLevel_WhenAssigned_ThenMinimumLevelRetainsIt(LogLevel level)
        {
            NuciLoggerSettings settings = new() { MinimumLevel = level };

            Assert.That(settings.MinimumLevel, Is.EqualTo(level));
        }

        [Test]
        public void GivenSettings_WhenCreated_ThenDefaultsAreApplied()
        {
            NuciLoggerSettings settings = new();

            Assert.That(settings.IsFileOutputEnabled, Is.True);
            Assert.That(settings.LogFilePath, Is.EqualTo("logfile.log"));
            Assert.That(settings.MinimumLevel, Is.EqualTo(LogLevel.Info));
            Assert.That(settings.LogLineFormat, Is.Not.Empty);
            Assert.That(settings.TimestampFormat, Is.Not.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void GivenValue_WhenAssigningIsFileOutputEnabled_ThenTheValueIsRetained(bool value)
        {
            NuciLoggerSettings settings = new() { IsFileOutputEnabled = value };

            Assert.That(settings.IsFileOutputEnabled, Is.EqualTo(value));
        }

        [TestCase("custom.log")]
        [TestCase("")]
        [TestCase("dir/custom.log")]
        public void GivenPath_WhenAssigned_ThenLogFilePathRetainsIt(string path)
        {
            NuciLoggerSettings settings = new() { LogFilePath = path };

            Assert.That(settings.LogFilePath, Is.EqualTo(path));
        }

        [Test]
        public void GivenTwoInstances_WhenCompared_ThenReferenceSemanticsApply()
        {
            NuciLoggerSettings first = new();
            NuciLoggerSettings second = new();

            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(first.Equals(second), Is.False);
            Assert.That(first.Equals(first), Is.True);
        }
    }
}
