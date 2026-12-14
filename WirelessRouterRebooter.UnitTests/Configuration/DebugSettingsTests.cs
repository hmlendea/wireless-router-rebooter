using System;
using NUnit.Framework;
using WirelessRouterRebooter.Configuration;

namespace WirelessRouterRebooter.UnitTests.Configuration
{
    public sealed class DebugSettingsTests
    {
        [Test]
        public void CrashScreenshotFileName_DefaultIsNull()
        {
            var settings = new DebugSettings();
            Assert.That(settings.CrashScreenshotFileName, Is.Null);
        }

        [Test]
        public void CrashScreenshotFileName_CanBeSetAndRetrieved()
        {
            var settings = new DebugSettings { CrashScreenshotFileName = "crash.png" };
            Assert.That(settings.CrashScreenshotFileName, Is.EqualTo("crash.png"));
        }

        [Test]
        public void CrashPageFileName_DefaultIsNull()
        {
            var settings = new DebugSettings();
            Assert.That(settings.CrashPageFileName, Is.Null);
        }

        [Test]
        public void CrashPageFileName_CanBeSetAndRetrieved()
        {
            var settings = new DebugSettings { CrashPageFileName = "crash.html" };
            Assert.That(settings.CrashPageFileName, Is.EqualTo("crash.html"));
        }

        [Test]
        public void IsDebugMode_DefaultIsFalse()
        {
            var settings = new DebugSettings();
            Assert.That(settings.IsDebugMode, Is.False);
        }

        [Test]
        public void IsDebugMode_CanBeSetAndRetrieved()
        {
            var settings = new DebugSettings { IsDebugMode = true };
            Assert.That(settings.IsDebugMode, Is.True);
        }

        [Test]
        public void IsCrashScreenshotEnabled_ReturnsFalse_WhenFileNameIsNull()
        {
            var settings = new DebugSettings { CrashScreenshotFileName = null };
            Assert.That(settings.IsCrashScreenshotEnabled, Is.False);
        }

        [Test]
        public void IsCrashScreenshotEnabled_ReturnsFalse_WhenFileNameIsEmpty()
        {
            var settings = new DebugSettings { CrashScreenshotFileName = "" };
            Assert.That(settings.IsCrashScreenshotEnabled, Is.False);
        }

        [Test]
        public void IsCrashScreenshotEnabled_ReturnsFalse_WhenFileNameIsWhitespace()
        {
            var settings = new DebugSettings { CrashScreenshotFileName = "   " };
            Assert.That(settings.IsCrashScreenshotEnabled, Is.False);
        }

        [Test]
        public void IsCrashScreenshotEnabled_ReturnsTrue_WhenFileNameIsSet()
        {
            var settings = new DebugSettings { CrashScreenshotFileName = "crash.png" };
            Assert.That(settings.IsCrashScreenshotEnabled, Is.True);
        }

        [Test]
        public void IsCrashPageEnabled_ReturnsFalse_WhenFileNameIsNull()
        {
            var settings = new DebugSettings { CrashPageFileName = null };
            Assert.That(settings.IsCrashPageEnabled, Is.False);
        }

        [Test]
        public void IsCrashPageEnabled_ReturnsFalse_WhenFileNameIsEmpty()
        {
            var settings = new DebugSettings { CrashPageFileName = "" };
            Assert.That(settings.IsCrashPageEnabled, Is.False);
        }

        [Test]
        public void IsCrashPageEnabled_ReturnsFalse_WhenFileNameIsWhitespace()
        {
            var settings = new DebugSettings { CrashPageFileName = "   " };
            Assert.That(settings.IsCrashPageEnabled, Is.False);
        }

        [Test]
        public void IsCrashPageEnabled_ReturnsTrue_WhenFileNameIsSet()
        {
            var settings = new DebugSettings { CrashPageFileName = "crash.html" };
            Assert.That(settings.IsCrashPageEnabled, Is.True);
        }

        [TestCase(null, false)]
        [TestCase("", false)]
        [TestCase(" ", false)]
        [TestCase("\t", false)]
        [TestCase("\r\n", false)]
        [TestCase("crash.png", true)]
        [TestCase(" crash.png ", true)]
        [TestCase("a", true)]
        public void GivenFileName_WhenReadingIsCrashScreenshotEnabled_ThenBlanknessIsReported(string fileName, bool expected)
        {
            DebugSettings settings = new() { CrashScreenshotFileName = fileName };

            Assert.That(settings.IsCrashScreenshotEnabled, Is.EqualTo(expected));
        }

        [TestCase(null, false)]
        [TestCase("", false)]
        [TestCase(" ", false)]
        [TestCase("\t", false)]
        [TestCase("\r\n", false)]
        [TestCase("crash.html", true)]
        [TestCase(" crash.html ", true)]
        [TestCase("a", true)]
        public void GivenFileName_WhenReadingIsCrashPageEnabled_ThenBlanknessIsReported(string fileName, bool expected)
        {
            DebugSettings settings = new() { CrashPageFileName = fileName };

            Assert.That(settings.IsCrashPageEnabled, Is.EqualTo(expected));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void GivenValue_WhenAssigningIsDebugMode_ThenTheValueIsRetained(bool value)
        {
            DebugSettings settings = new() { IsDebugMode = value };

            Assert.That(settings.IsDebugMode, Is.EqualTo(value));
        }

        [Test]
        public void GivenSettings_WhenFileNamesChange_ThenEnabledFlagsTrackThem()
        {
            DebugSettings settings = new();

            settings.CrashScreenshotFileName = "shot.png";
            Assert.That(settings.IsCrashScreenshotEnabled, Is.True);

            settings.CrashScreenshotFileName = "  ";
            Assert.That(settings.IsCrashScreenshotEnabled, Is.False);

            settings.CrashPageFileName = "page.html";
            Assert.That(settings.IsCrashPageEnabled, Is.True);

            settings.CrashPageFileName = null;
            Assert.That(settings.IsCrashPageEnabled, Is.False);
        }

        [Test]
        public void GivenSettings_WhenBothFileNamesAreSet_ThenBothFlagsAreEnabledIndependently()
        {
            DebugSettings settings = new()
            {
                CrashScreenshotFileName = "shot.png",
                CrashPageFileName = "   "
            };

            Assert.That(settings.IsCrashScreenshotEnabled, Is.True);
            Assert.That(settings.IsCrashPageEnabled, Is.False);

            settings.CrashScreenshotFileName = "";
            settings.CrashPageFileName = "page.html";

            Assert.That(settings.IsCrashScreenshotEnabled, Is.False);
            Assert.That(settings.IsCrashPageEnabled, Is.True);
        }

        [Test]
        public void GivenTwoInstances_WhenCompared_ThenReferenceSemanticsApply()
        {
            DebugSettings first = new() { CrashScreenshotFileName = "crash.png" };
            DebugSettings second = new() { CrashScreenshotFileName = "crash.png" };

            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(first.Equals(second), Is.False);
            Assert.That(first.Equals(first), Is.True);
        }
    }
}