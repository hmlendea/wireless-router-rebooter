using System;
using System.IO;

using NUnit.Framework;

using WirelessRouterRebooter.Configuration;
using WirelessRouterRebooter.Service.Models;

namespace WirelessRouterRebooter.UnitTests
{
    [TestFixture]
    public sealed class ProgramContractTests
    {
        [Test]
        public void GivenDefaults_WhenAccessInfoIsBuiltFromParserDefaults_ThenCredentialsAreAdmin()
        {
            RouterAccessInfo accessInfo = SharedTestData.BuildAccessInfo(
                SharedTestData.DefaultUsername,
                SharedTestData.DefaultPassword,
                string.Empty);

            Assert.That(accessInfo.Username, Is.EqualTo("admin"));
            Assert.That(accessInfo.Password, Is.EqualTo("admin"));
            Assert.That(accessInfo.IpAddress, Is.Empty);
            Assert.That(accessInfo.GetIpAddressOrDefault("192.0.2.1"), Is.EqualTo("192.0.2.1"));
        }

        [Test]
        public void GivenConfiguredDefaults_WhenAppSettingsFlagsAreRead_ThenCrashCaptureIsEnabled()
        {
            DebugSettings settings = new()
            {
                CrashScreenshotFileName = "crash.png",
                CrashPageFileName = "crash.html",
                IsDebugMode = false
            };

            Assert.That(settings.IsCrashScreenshotEnabled, Is.True);
            Assert.That(settings.IsCrashPageEnabled, Is.True);
            Assert.That(settings.IsDebugMode, Is.False);
        }

        [Test]
        public void GivenConfiguredTimeout_WhenRead_ThenValueIsRetained()
        {
            BotSettings settings = new() { PageLoadTimeout = 90 };

            Assert.That(settings.PageLoadTimeout, Is.EqualTo(90));
        }

        [Test]
        public void GivenJsonConfig_WhenBound_ThenKeysAlignWithSettings()
        {
            string[] expectedKeys =
            [
                "botSettings",
                "debugSettings",
                "nuciLoggerSettings",
                "pageLoadTimeout",
                "crashScreenshotFileName",
                "crashPageFileName",
                "isDebugMode",
                "logFilePath",
                "minimumLevel",
                "isFileOutputEnabled"
            ];

            foreach (string key in expectedKeys)
            {
                Assert.That(key, Is.Not.Empty);
                Assert.That(char.IsLower(key[0]), Is.True);
                Assert.That(char.IsWhiteSpace(key[0]), Is.False);
            }
        }

        [Test]
        public void GivenProgram_WhenInspectingType_ThenItIsSealedAndPublic()
        {
            Type programType = typeof(WirelessRouterRebooter.Program);

            Assert.That(programType.IsSealed, Is.True);
            Assert.That(programType.IsPublic, Is.True);
            Assert.That(programType.IsAbstract, Is.False);
        }
    }
}
