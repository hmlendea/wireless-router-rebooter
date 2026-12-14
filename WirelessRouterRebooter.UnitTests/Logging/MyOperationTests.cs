using NUnit.Framework;

using NuciLog.Core;

using WirelessRouterRebooter.Logging;

namespace WirelessRouterRebooter.UnitTests.Logging
{
    [TestFixture]
    public sealed class MyOperationTests
    {
        [Test]
        public void GivenMyOperation_WhenReadingLogIn_ThenNameIsLogIn()
        {
            Assert.That(MyOperation.LogIn.Name, Is.EqualTo("LogIn"));
        }

        [Test]
        public void GivenMyOperation_WhenReadingReboot_ThenNameIsReboot()
        {
            Assert.That(MyOperation.Reboot.Name, Is.EqualTo("Reboot"));
        }

        [Test]
        public void GivenMyOperation_WhenReadingParseArguments_ThenNameIsParseArguments()
        {
            Assert.That(MyOperation.ParseArguments.Name, Is.EqualTo("ParseArguments"));
        }

        [TestCase("LogIn", "LogIn")]
        [TestCase("Reboot", "Reboot")]
        [TestCase("ParseArguments", "ParseArguments")]
        public void GivenPropertyName_WhenReadingTheOperation_ThenNameMatchesTheProperty(string propertyName, string expectedName)
        {
            Operation operation = propertyName switch
            {
                "LogIn" => MyOperation.LogIn,
                "Reboot" => MyOperation.Reboot,
                _ => MyOperation.ParseArguments
            };

            Assert.That(operation.Name, Is.EqualTo(expectedName));
        }

        [Test]
        public void GivenMyOperation_WhenReadingValues_ThenEachIsAnOperationInstance()
        {
            Assert.That(MyOperation.LogIn, Is.InstanceOf<Operation>());
            Assert.That(MyOperation.Reboot, Is.InstanceOf<Operation>());
            Assert.That(MyOperation.ParseArguments, Is.InstanceOf<Operation>());
        }

        [Test]
        public void GivenMyOperation_WhenReadingValue_ThenRuntimeTypeIsMyOperation()
        {
            Assert.That(MyOperation.LogIn.GetType().FullName, Is.EqualTo("WirelessRouterRebooter.Logging.MyOperation"));
            Assert.That(MyOperation.Reboot.GetType().FullName, Is.EqualTo("WirelessRouterRebooter.Logging.MyOperation"));
            Assert.That(MyOperation.ParseArguments.GetType().FullName, Is.EqualTo("WirelessRouterRebooter.Logging.MyOperation"));
        }

        [Test]
        public void GivenMyOperation_WhenReadingValues_ThenEachAccessReturnsANewInstance()
        {
            Assert.That(MyOperation.LogIn, Is.Not.SameAs(MyOperation.LogIn));
            Assert.That(MyOperation.Reboot, Is.Not.SameAs(MyOperation.Reboot));
            Assert.That(MyOperation.ParseArguments, Is.Not.SameAs(MyOperation.ParseArguments));
        }

        [Test]
        public void GivenMyOperation_WhenReadingValues_ThenInstancesAreNotEqualAcrossAccesses()
        {
            Assert.That(MyOperation.LogIn.Equals(MyOperation.LogIn), Is.False);
            Assert.That(MyOperation.Reboot.Equals(MyOperation.Reboot), Is.False);
        }

        [Test]
        public void GivenMyOperation_WhenReadingValues_ThenNamesAreStableAcrossAccesses()
        {
            Assert.That(MyOperation.LogIn.Name, Is.EqualTo(MyOperation.LogIn.Name));
            Assert.That(MyOperation.Reboot.Name, Is.EqualTo(MyOperation.Reboot.Name));
        }

        [Test]
        public void GivenMyOperation_WhenComparingItsValues_ThenAllNamesAreDistinct()
        {
            Assert.That(MyOperation.LogIn.Name, Is.Not.EqualTo(MyOperation.Reboot.Name));
            Assert.That(MyOperation.LogIn.Name, Is.Not.EqualTo(MyOperation.ParseArguments.Name));
            Assert.That(MyOperation.Reboot.Name, Is.Not.EqualTo(MyOperation.ParseArguments.Name));
        }
    }
}
