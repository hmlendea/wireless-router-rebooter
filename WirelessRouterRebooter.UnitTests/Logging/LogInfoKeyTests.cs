using System;

using NUnit.Framework;

using NuciLog.Core;

using WirelessRouterRebooter.UnitTests.Fakes;

namespace WirelessRouterRebooter.UnitTests.Logging
{
    [TestFixture]
    public sealed class LogInfoKeyTests
    {
        [TestCase("key")]
        [TestCase("")]
        [TestCase(" padded ")]
        [TestCase("Key.With.Dots")]
        public void GivenName_WhenConstructingLogInfoKey_ThenNameIsRetained(string name)
        {
            DummyLogInfoKey key = new(name);

            Assert.That(key.Name, Is.EqualTo(name));
        }

        [Test]
        public void GivenNameOnly_WhenConstructingLogInfoKey_ThenItIsNotSensitive()
        {
            DummyLogInfoKey key = new("key");

            Assert.That(key.IsSensitive, Is.False);
        }

        [Test]
        public void GivenSensitiveFlag_WhenConstructingLogInfoKey_ThenTheFlagIsRetained()
        {
            Assert.That(new DummyLogInfoKey("key", true).IsSensitive, Is.True);
            Assert.That(new DummyLogInfoKey("key", false).IsSensitive, Is.False);
        }

        [Test]
        public void GivenSameName_WhenComparingKeys_ThenTheyAreEqualWithEqualHashCodes()
        {
            DummyLogInfoKey first = new("key");
            DummyLogInfoKey second = new("key");

            Assert.That(first.Equals(second), Is.True);
            Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
            Assert.That(first, Is.Not.SameAs(second));
        }

        [Test]
        public void GivenDifferentNames_WhenComparingKeys_ThenTheyAreNotEqual()
        {
            DummyLogInfoKey first = new("alpha");
            DummyLogInfoKey second = new("beta");

            Assert.That(first.Equals(second), Is.False);
        }

        [Test]
        public void GivenSameNameAndDifferentSensitivity_WhenComparingKeys_ThenNameDrivesEquality()
        {
            DummyLogInfoKey sensitive = new("key", true);
            DummyLogInfoKey plain = new("key", false);

            Assert.That(sensitive.Equals(plain), Is.EqualTo(plain.Equals(sensitive)));
            Assert.That(sensitive.GetHashCode(), Is.EqualTo(plain.GetHashCode()));
        }

        [Test]
        public void GivenKey_WhenComparingWithOtherValues_ThenEqualityFails()
        {
            DummyLogInfoKey key = new("key");
            object other = "key";

            Assert.That(key.Equals(other), Is.False);
            Assert.That(key.Equals(42), Is.False);
        }

        [Test]
        public void GivenKey_WhenComparingWithNull_ThenNullReferenceExceptionIsThrown()
        {
            DummyLogInfoKey key = new("key");
            LogInfoKey other = null;

            Assert.That(() => key.Equals(other), Throws.TypeOf<NullReferenceException>());
        }

        [Test]
        public void GivenKey_WhenComparingWithItself_ThenItIsEqual()
        {
            DummyLogInfoKey key = new("key");

            Assert.That(key.Equals(key), Is.True);
        }
    }
}