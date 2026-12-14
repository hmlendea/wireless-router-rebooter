using System;

using NUnit.Framework;

using NuciLog.Core;

using WirelessRouterRebooter.Logging;

namespace WirelessRouterRebooter.UnitTests.Logging
{
    [TestFixture]
    public sealed class MyLogInfoKeyTests
    {
        [Test]
        public void GivenMyLogInfoKey_WhenReadingKeys_ThenNamesMatchTheirProperties()
        {
            Assert.That(MyLogInfoKey.IpAddress.Name, Is.EqualTo("IpAddress"));
            Assert.That(MyLogInfoKey.Username.Name, Is.EqualTo("Username"));
            Assert.That(MyLogInfoKey.BrandName.Name, Is.EqualTo("BrandName"));
            Assert.That(MyLogInfoKey.ModelName.Name, Is.EqualTo("ModelName"));
            Assert.That(MyLogInfoKey.RouterProcessor.Name, Is.EqualTo("RouterProcessor"));
        }

        [Test]
        public void GivenMyLogInfoKey_WhenReadingKeys_ThenNoneIsMarkedSensitive()
        {
            Assert.That(MyLogInfoKey.IpAddress.IsSensitive, Is.False);
            Assert.That(MyLogInfoKey.Username.IsSensitive, Is.False);
            Assert.That(MyLogInfoKey.BrandName.IsSensitive, Is.False);
            Assert.That(MyLogInfoKey.ModelName.IsSensitive, Is.False);
            Assert.That(MyLogInfoKey.RouterProcessor.IsSensitive, Is.False);
        }

        [Test]
        public void GivenMyLogInfoKey_WhenReadingKeys_ThenEachAccessReturnsANewInstance()
        {
            Assert.That(MyLogInfoKey.IpAddress, Is.Not.SameAs(MyLogInfoKey.IpAddress));
            Assert.That(MyLogInfoKey.Username, Is.Not.SameAs(MyLogInfoKey.Username));
        }

        [Test]
        public void GivenMyLogInfoKey_WhenReadingKey_ThenRuntimeTypeIsMyLogInfoKey()
        {
            Assert.That(MyLogInfoKey.IpAddress.GetType().FullName, Is.EqualTo("WirelessRouterRebooter.Logging.MyLogInfoKey"));
            Assert.That(MyLogInfoKey.RouterProcessor.GetType().FullName, Is.EqualTo("WirelessRouterRebooter.Logging.MyLogInfoKey"));
        }

        [Test]
        public void GivenMyLogInfoKey_WhenComparingSameNamedKeys_ThenTheyAreEqualWithEqualHashCodes()
        {
            Assert.That(MyLogInfoKey.IpAddress.Equals(MyLogInfoKey.IpAddress), Is.True);
            Assert.That(MyLogInfoKey.IpAddress.GetHashCode(), Is.EqualTo(MyLogInfoKey.IpAddress.GetHashCode()));
            Assert.That(MyLogInfoKey.Username.Equals(MyLogInfoKey.Username), Is.True);
        }

        [Test]
        public void GivenMyLogInfoKey_WhenComparingDifferentKeys_ThenTheyAreNotEqual()
        {
            Assert.That(MyLogInfoKey.IpAddress.Equals(MyLogInfoKey.Username), Is.False);
            Assert.That(MyLogInfoKey.BrandName.Equals(MyLogInfoKey.ModelName), Is.False);
            Assert.That(MyLogInfoKey.IpAddress.Equals(MyLogInfoKey.RouterProcessor), Is.False);
        }

        [Test]
        public void GivenMyLogInfoKey_WhenComparingWithOtherValues_ThenEqualityFails()
        {
            object other = "IpAddress";

            Assert.That(MyLogInfoKey.IpAddress.Equals(other), Is.False);
            Assert.That(MyLogInfoKey.IpAddress.Equals(42), Is.False);
        }

        [Test]
        public void GivenMyLogInfoKey_WhenComparingWithNull_ThenNullReferenceExceptionIsThrown()
        {
            LogInfoKey key = MyLogInfoKey.IpAddress;
            LogInfoKey other = null;

            Assert.That(() => key.Equals(other), Throws.TypeOf<NullReferenceException>());
        }

        [TestCase("IpAddress")]
        [TestCase("Username")]
        [TestCase("BrandName")]
        [TestCase("ModelName")]
        [TestCase("RouterProcessor")]
        public void GivenKeyName_WhenReadingTheKey_ThenItsNameRoundTrips(string expectedName)
        {
            LogInfoKey key = GetKeyByName(expectedName);

            Assert.That(key.Name, Is.EqualTo(expectedName));
        }

        private static LogInfoKey GetKeyByName(string name)
        {
            LogInfoKey key = MyLogInfoKey.IpAddress;

            if (name == "Username")
            {
                key = MyLogInfoKey.Username;
            }
            else if (name == "BrandName")
            {
                key = MyLogInfoKey.BrandName;
            }
            else if (name == "ModelName")
            {
                key = MyLogInfoKey.ModelName;
            }
            else if (name == "RouterProcessor")
            {
                key = MyLogInfoKey.RouterProcessor;
            }

            return key;
        }
    }
}
