using NUnit.Framework;

using NuciLog.Core;

using WirelessRouterRebooter.UnitTests.Fakes;

namespace WirelessRouterRebooter.UnitTests.Logging
{
    [TestFixture]
    public sealed class OperationStatusTests
    {
        [Test]
        public void GivenOperationStatus_WhenReadingBuiltIns_ThenNamesMatchTheirProperties()
        {
            Assert.That(OperationStatus.Started.Name, Is.EqualTo("Started"));
            Assert.That(OperationStatus.Success.Name, Is.EqualTo("Success"));
            Assert.That(OperationStatus.Failure.Name, Is.EqualTo("Failure"));
            Assert.That(OperationStatus.InProgress.Name, Is.EqualTo("InProgress"));
            Assert.That(OperationStatus.Unknown.Name, Is.EqualTo("Unknown"));
        }

        [Test]
        public void GivenOperationStatus_WhenReadingBuiltIn_ThenRuntimeTypeIsOperationStatus()
        {
            Assert.That(OperationStatus.Started.GetType().FullName, Is.EqualTo("NuciLog.Core.OperationStatus"));
            Assert.That(OperationStatus.Failure.GetType().FullName, Is.EqualTo("NuciLog.Core.OperationStatus"));
        }

        [Test]
        public void GivenOperationStatus_WhenReadingBuiltIns_ThenEachAccessReturnsANewInstance()
        {
            Assert.That(OperationStatus.Started, Is.Not.SameAs(OperationStatus.Started));
            Assert.That(OperationStatus.Success, Is.Not.SameAs(OperationStatus.Success));
            Assert.That(OperationStatus.Failure, Is.Not.SameAs(OperationStatus.Failure));
        }

        [Test]
        public void GivenOperationStatus_WhenComparingAccesses_ThenTheyAreNotEqual()
        {
            Assert.That(OperationStatus.Started.Equals(OperationStatus.Started), Is.False);
            Assert.That(OperationStatus.Started.Equals(OperationStatus.Success), Is.False);
        }

        [TestCase("started", "started")]
        [TestCase("", "")]
        [TestCase(" padded ", " padded ")]
        [TestCase("Started", "Started")]
        public void GivenName_WhenConstructingOperationStatus_ThenNameIsRetained(string name, string expected)
        {
            DummyOperationStatus status = new(name);

            Assert.That(status.Name, Is.EqualTo(expected));
        }

        [Test]
        public void GivenName_WhenConstructingOperationStatus_ThenRuntimeTypeIsTheSubclass()
        {
            DummyOperationStatus status = new("Custom");

            Assert.That(status.GetType().FullName, Is.EqualTo("WirelessRouterRebooter.UnitTests.Fakes.DummyOperationStatus"));
            Assert.That(status, Is.InstanceOf<OperationStatus>());
        }

        [Test]
        public void GivenTwoStatusesWithSameName_WhenComparing_ThenReferenceSemanticsApply()
        {
            DummyOperationStatus first = new("Custom");
            DummyOperationStatus second = new("Custom");

            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(first.Equals(second), Is.False);
            Assert.That(first.Equals(first), Is.True);
        }
    }
}
