using NUnit.Framework;

using NuciLog.Core;

using WirelessRouterRebooter.UnitTests.Fakes;

namespace WirelessRouterRebooter.UnitTests.Logging
{
    [TestFixture]
    public sealed class OperationTests
    {
        [Test]
        public void GivenOperation_WhenReadingBuiltIns_ThenNamesMatchTheirProperties()
        {
            Assert.That(Operation.StartUp.Name, Is.EqualTo("StartUp"));
            Assert.That(Operation.ShutDown.Name, Is.EqualTo("ShutDown"));
            Assert.That(Operation.Unknown.Name, Is.EqualTo("Unknown"));
        }

        [Test]
        public void GivenOperation_WhenReadingBuiltIn_ThenRuntimeTypeIsOperation()
        {
            Assert.That(Operation.StartUp.GetType().FullName, Is.EqualTo("NuciLog.Core.Operation"));
            Assert.That(Operation.Unknown.GetType().FullName, Is.EqualTo("NuciLog.Core.Operation"));
        }

        [Test]
        public void GivenOperation_WhenReadingBuiltIns_ThenEachAccessReturnsANewInstance()
        {
            Assert.That(Operation.StartUp, Is.Not.SameAs(Operation.StartUp));
            Assert.That(Operation.ShutDown, Is.Not.SameAs(Operation.ShutDown));
            Assert.That(Operation.Unknown, Is.Not.SameAs(Operation.Unknown));
        }

        [Test]
        public void GivenOperation_WhenComparingAccesses_ThenTheyAreNotEqual()
        {
            Assert.That(Operation.StartUp.Equals(Operation.StartUp), Is.False);
            Assert.That(Operation.StartUp.Equals(Operation.ShutDown), Is.False);
        }

        [TestCase("login", "login")]
        [TestCase("", "")]
        [TestCase(" padded ", " padded ")]
        [TestCase("LogIn", "LogIn")]
        public void GivenName_WhenConstructingOperation_ThenNameIsRetained(string name, string expected)
        {
            DummyOperation operation = new(name);

            Assert.That(operation.Name, Is.EqualTo(expected));
        }

        [Test]
        public void GivenName_WhenConstructingOperation_ThenRuntimeTypeIsTheSubclass()
        {
            DummyOperation operation = new("Dummy");

            Assert.That(operation.GetType().FullName, Is.EqualTo("WirelessRouterRebooter.UnitTests.Fakes.DummyOperation"));
            Assert.That(operation, Is.InstanceOf<Operation>());
        }

        [Test]
        public void GivenTwoOperationsWithSameName_WhenComparing_ThenReferenceSemanticsApply()
        {
            DummyOperation first = new("Dummy");
            DummyOperation second = new("Dummy");

            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(first.Equals(second), Is.False);
            Assert.That(first.Equals(first), Is.True);
        }
    }
}
