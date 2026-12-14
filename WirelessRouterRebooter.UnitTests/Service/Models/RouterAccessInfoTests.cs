using System;
using NUnit.Framework;
using WirelessRouterRebooter.Service.Models;

namespace WirelessRouterRebooter.UnitTests.Service.Models
{
    public sealed class RouterAccessInfoTests
    {
        [Test]
        public void GetIpAddressOrDefault_ReturnsDefault_WhenIpAddressIsNull()
        {
            var info = new RouterAccessInfo { IpAddress = null };
            Assert.That(info.GetIpAddressOrDefault("192.168.1.1"), Is.EqualTo("192.168.1.1"));
        }

        [Test]
        public void GetIpAddressOrDefault_ReturnsDefault_WhenIpAddressIsEmpty()
        {
            var info = new RouterAccessInfo { IpAddress = "" };
            Assert.That(info.GetIpAddressOrDefault("192.168.1.1"), Is.EqualTo("192.168.1.1"));
        }

        [Test]
        public void GetIpAddressOrDefault_ReturnsDefault_WhenIpAddressIsWhitespace()
        {
            var info = new RouterAccessInfo { IpAddress = "   " };
            Assert.That(info.GetIpAddressOrDefault("192.168.1.1"), Is.EqualTo("192.168.1.1"));
        }

        [Test]
        public void GetIpAddressOrDefault_ReturnsIpAddress_WhenIpAddressIsSet()
        {
            var info = new RouterAccessInfo { IpAddress = "10.0.0.1" };
            Assert.That(info.GetIpAddressOrDefault("192.168.1.1"), Is.EqualTo("10.0.0.1"));
        }

        [Test]
        public void GetIpAddressOrDefault_ReturnsIpAddress_WhenIpAddressHasWhitespace()
        {
            var info = new RouterAccessInfo { IpAddress = "  10.0.0.1  " };
            Assert.That(info.GetIpAddressOrDefault("192.168.1.1"), Is.EqualTo("  10.0.0.1  "));
        }

        [Test]
        public void Username_CanBeSetAndRetrieved()
        {
            var info = new RouterAccessInfo { Username = "admin" };
            Assert.That(info.Username, Is.EqualTo("admin"));
        }

        [Test]
        public void Password_CanBeSetAndRetrieved()
        {
            var info = new RouterAccessInfo { Password = "secret" };
            Assert.That(info.Password, Is.EqualTo("secret"));
        }

        [Test]
        public void IpAddress_CanBeSetAndRetrieved()
        {
            var info = new RouterAccessInfo { IpAddress = "192.168.0.1" };
            Assert.That(info.IpAddress, Is.EqualTo("192.168.0.1"));
        }

        [Test]
        public void DefaultConstructor_CreatesInstanceWithNullProperties()
        {
            var info = new RouterAccessInfo();
            Assert.That(info.Username, Is.Null);
            Assert.That(info.Password, Is.Null);
            Assert.That(info.IpAddress, Is.Null);
        }

        [TestCase(null, "192.0.2.1", "192.0.2.1")]
        [TestCase("", "192.0.2.1", "192.0.2.1")]
        [TestCase("\t", "192.0.2.1", "192.0.2.1")]
        [TestCase("\r\n", "192.0.2.1", "192.0.2.1")]
        [TestCase("192.0.2.9", "192.0.2.1", "192.0.2.9")]
        [TestCase("router.example.com", "192.0.2.1", "router.example.com")]
        [TestCase("0.0.0.0", "192.0.2.1", "0.0.0.0")]
        [TestCase("255.255.255.255", "192.0.2.1", "255.255.255.255")]
        [TestCase("2001:db8::1", "192.0.2.1", "2001:db8::1")]
        [TestCase(null, null, null)]
        [TestCase("", "", "")]
        [TestCase("192.0.2.9", null, "192.0.2.9")]
        [TestCase(null, "", "")]
        public void GivenIpAddress_WhenGettingIpAddressOrDefault_ThenInstanceValueOrDefaultIsReturned(string ipAddress, string defaultIpAddress, string expected)
        {
            RouterAccessInfo info = new() { IpAddress = ipAddress };

            Assert.That(
                info.GetIpAddressOrDefault(defaultIpAddress),
                Is.EqualTo(expected));
        }

        [Test]
        public void GivenIpAddress_WhenGettingIpAddressOrDefault_ThenRepeatedCallsAreStable()
        {
            RouterAccessInfo info = new() { IpAddress = "192.0.2.77" };

            Assert.That(info.GetIpAddressOrDefault("192.0.2.1"), Is.EqualTo("192.0.2.77"));
            Assert.That(info.GetIpAddressOrDefault("192.0.2.1"), Is.EqualTo("192.0.2.77"));
            Assert.That(info.GetIpAddressOrDefault("192.0.2.254"), Is.EqualTo("192.0.2.77"));
        }

        [Test]
        public void GivenInstance_WhenPropertiesAreMutated_ThenValuesTrackEachAssignment()
        {
            RouterAccessInfo info = new();

            info.Username = "DummyUser";
            Assert.That(info.Username, Is.EqualTo("DummyUser"));

            info.Username = null;
            Assert.That(info.Username, Is.Null);

            info.Password = "solaire_of_astora!";
            Assert.That(info.Password, Is.EqualTo("solaire_of_astora!"));

            info.IpAddress = "192.0.2.10";
            Assert.That(info.IpAddress, Is.EqualTo("192.0.2.10"));
            Assert.That(info.GetIpAddressOrDefault("192.0.2.1"), Is.EqualTo("192.0.2.10"));

            info.IpAddress = "   ";
            Assert.That(info.GetIpAddressOrDefault("192.0.2.1"), Is.EqualTo("192.0.2.1"));
        }

        [Test]
        public void GivenTwoInstances_WhenCompared_ThenReferenceInequalityHoldsByDefault()
        {
            RouterAccessInfo first = new() { IpAddress = "192.0.2.1", Username = "admin", Password = "admin" };
            RouterAccessInfo second = new() { IpAddress = "192.0.2.1", Username = "admin", Password = "admin" };

            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(first.Equals(second), Is.False);
            Assert.That(first.Equals(first), Is.True);
        }
    }
}