using System;
using NUnit.Framework;
using WirelessRouterRebooter.Configuration;

namespace WirelessRouterRebooter.UnitTests.Configuration
{
    public sealed class BotSettingsTests
    {
        [Test]
        public void PageLoadTimeout_DefaultIsZero()
        {
            var settings = new BotSettings();
            Assert.That(settings.PageLoadTimeout, Is.EqualTo(0));
        }

        [Test]
        public void PageLoadTimeout_CanBeSetAndRetrieved()
        {
            var settings = new BotSettings { PageLoadTimeout = 30 };
            Assert.That(settings.PageLoadTimeout, Is.EqualTo(30));
        }

        [Test]
        public void PageLoadTimeout_CanBeNegative()
        {
            var settings = new BotSettings { PageLoadTimeout = -1 };
            Assert.That(settings.PageLoadTimeout, Is.EqualTo(-1));
        }

        [Test]
        public void PageLoadTimeout_CanBeMaxInt()
        {
            var settings = new BotSettings { PageLoadTimeout = int.MaxValue };
            Assert.That(settings.PageLoadTimeout, Is.EqualTo(int.MaxValue));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(30)]
        [TestCase(90)]
        [TestCase(-1)]
        [TestCase(int.MaxValue)]
        [TestCase(int.MinValue)]
        public void GivenTimeout_WhenAssigned_ThenPageLoadTimeoutRetainsTheValue(int timeout)
        {
            BotSettings settings = new() { PageLoadTimeout = timeout };

            Assert.That(settings.PageLoadTimeout, Is.EqualTo(timeout));
        }

        [Test]
        public void GivenSettings_WhenTimeoutIsMutated_ThenEachAssignmentIsRetained()
        {
            BotSettings settings = new();

            settings.PageLoadTimeout = 90;
            Assert.That(settings.PageLoadTimeout, Is.EqualTo(90));

            settings.PageLoadTimeout = 0;
            Assert.That(settings.PageLoadTimeout, Is.EqualTo(0));

            settings.PageLoadTimeout = -5;
            Assert.That(settings.PageLoadTimeout, Is.EqualTo(-5));
        }

        [Test]
        public void GivenTwoInstances_WhenCompared_ThenReferenceSemanticsApply()
        {
            BotSettings first = new() { PageLoadTimeout = 42 };
            BotSettings second = new() { PageLoadTimeout = 42 };

            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(first.Equals(second), Is.False);
            Assert.That(first.Equals(first), Is.True);
        }
    }
}