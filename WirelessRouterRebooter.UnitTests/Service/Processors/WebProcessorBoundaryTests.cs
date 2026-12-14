using System;

using Moq;

using NuciWeb;
using NuciWeb.Automation;

using NUnit.Framework;

using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;

namespace WirelessRouterRebooter.UnitTests.Service.Processors
{
    [TestFixture]
    public sealed class WebProcessorBoundaryTests
    {
        private Mock<IWebProcessor> webProcessorMock = null!;

        [SetUp]
        public void SetUp()
        {
            webProcessorMock = new Mock<IWebProcessor>();
        }

        [Test]
        public void GivenCompal_WhenLoggingInWithNullUsername_ThenNullIsPassedToSetText()
        {
            RouterAccessInfo accessInfo = new() { Username = null, Password = null };
            CompalCH7465VF processor = new(webProcessorMock.Object, null);

            processor.LogIn(accessInfo);

            webProcessorMock.Verify(w => w.SetText(Select.ByName("loginUsername"), null), Times.Once);
            webProcessorMock.Verify(w => w.SetText(Select.ByName("loginPassword"), null), Times.Once);
        }

        [Test]
        public void GivenTpLink_WhenLoggingInWithNullAccessInfo_ThenNullReferenceExceptionIsThrown()
        {
            TpLinkMR105Processor processor = new(webProcessorMock.Object, null);

            Assert.That(() => processor.LogIn(null), Throws.TypeOf<NullReferenceException>());
        }

        [Test]
        public void GivenZte_WhenLoggingInWithNullAccessInfo_ThenNullReferenceExceptionIsThrown()
        {
            ZteF660 processor = new(webProcessorMock.Object, null);

            Assert.That(() => processor.LogIn(null), Throws.TypeOf<NullReferenceException>());
        }

        [Test]
        public void GivenCompal_WhenLoggingInWithNullAccessInfo_ThenNullReferenceExceptionIsThrown()
        {
            CompalCH7465VF processor = new(webProcessorMock.Object, null);

            Assert.That(() => processor.LogIn(null), Throws.TypeOf<NullReferenceException>());
        }

        [Test]
        public void GivenCompal_WhenWaitsFail_ThenLogInAbortsBeforeCredentialEntry()
        {
            RouterAccessInfo accessInfo = new() { Username = "admin", Password = "admin" };
            InvalidOperationException exception = new("wait failed");
            webProcessorMock.Setup(w => w.Wait(5000)).Throws(exception);
            CompalCH7465VF processor = new(webProcessorMock.Object, null);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => processor.LogIn(accessInfo));

            Assert.That(thrown, Is.SameAs(exception));
            webProcessorMock.Verify(w => w.SetText(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void GivenTpLink_WhenPanelWaitFails_ThenExceptionPropagates()
        {
            RouterAccessInfo accessInfo = new() { Password = "admin" };
            InvalidOperationException exception = new("panel never appeared");
            webProcessorMock.Setup(w => w.WaitForAnyElementToBeVisible(It.IsAny<string>(), It.IsAny<string>())).Throws(exception);
            TpLinkMR105Processor processor = new(webProcessorMock.Object, null);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => processor.LogIn(accessInfo));

            Assert.That(thrown, Is.SameAs(exception));
            webProcessorMock.Verify(w => w.SetText(Select.ById("pc-login-password"), "admin"), Times.Once);
        }
    }
}
