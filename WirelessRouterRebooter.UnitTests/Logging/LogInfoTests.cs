using System;

using NUnit.Framework;

using NuciLog.Core;

using WirelessRouterRebooter.Logging;

namespace WirelessRouterRebooter.UnitTests.Logging
{
    [TestFixture]
    public sealed class LogInfoTests
    {
        [TestCase("192.0.2.1", "192.0.2.1")]
        [TestCase("", "")]
        [TestCase("  padded  ", "  padded  ")]
        [TestCase("not an ip", "not an ip")]
        public void GivenKeyAndText_WhenConstructingLogInfo_ThenKeyAndValueAreRetained(string value, string expected)
        {
            LogInfo info = new(MyLogInfoKey.IpAddress, value);

            Assert.That(info.Key, Is.EqualTo(MyLogInfoKey.IpAddress));
            Assert.That(info.Value, Is.EqualTo(expected));
        }

        [Test]
        public void GivenNullValue_WhenConstructingLogInfo_ThenValueIsNull()
        {
            LogInfo info = new(MyLogInfoKey.IpAddress, (string)null);

            Assert.That(info.Key, Is.EqualTo(MyLogInfoKey.IpAddress));
            Assert.That(info.Value, Is.Null);
        }

        [TestCase(42, "42")]
        [TestCase(0, "0")]
        [TestCase(-7, "-7")]
        [TestCase(true, "True")]
        public void GivenKeyAndObject_WhenConstructingLogInfo_ThenValueIsStringified(object value, string expected)
        {
            LogInfo info = new(MyLogInfoKey.IpAddress, value);

            Assert.That(info.Value, Is.EqualTo(expected));
        }

        [Test]
        public void GivenKeyAndNullObject_WhenConstructingLogInfo_ThenValueIsEmpty()
        {
            LogInfo info = new(MyLogInfoKey.IpAddress, (object)null);

            Assert.That(info.Value, Is.Empty);
        }

        [Test]
        public void GivenLogInfo_WhenComparing_ThenReferenceSemanticsApply()
        {
            LogInfo first = new(MyLogInfoKey.IpAddress, "192.0.2.1");
            LogInfo second = new(MyLogInfoKey.IpAddress, "192.0.2.1");

            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(first.Equals(second), Is.False);
            Assert.That(first.Equals(first), Is.True);
        }

        [Test]
        public void GivenTwoLogInfos_WhenComparingDifferentKeys_ThenTheyAreNotEqual()
        {
            LogInfo first = new(MyLogInfoKey.IpAddress, "192.0.2.1");
            LogInfo second = new(MyLogInfoKey.Username, "192.0.2.1");

            Assert.That(first.Equals(second), Is.False);
        }

        [TestCase("yyyy-MM-dd", "2026-12-14", DateTimeKind.Unspecified)]
        [TestCase("HH:mm:ss", "13:45:07", DateTimeKind.Utc)]
        [TestCase("s", "2026-12-14T13:45:07", DateTimeKind.Local)]
        public void GivenDateTimeAndFormat_WhenConstructingLogInfo_ThenFormattedValueIsRetained(string format, string expected, DateTimeKind kind)
        {
            DateTime value = new(2026, 12, 14, 13, 45, 7, kind);
            LogInfo info = new(MyLogInfoKey.IpAddress, value, format);

            Assert.That(info.Key, Is.EqualTo(MyLogInfoKey.IpAddress));
            Assert.That(info.Value, Is.EqualTo(expected));
        }

        [Test]
        public void GivenDateTimeOffsetAndFormat_WhenConstructingLogInfo_ThenFormattedValueIsRetained()
        {
            DateTimeOffset value = new(2026, 12, 14, 13, 45, 7, TimeSpan.Zero);
            LogInfo info = new(MyLogInfoKey.IpAddress, value, "yyyy-MM-dd");

            Assert.That(info.Value, Is.EqualTo("2026-12-14"));
        }
    }
}
