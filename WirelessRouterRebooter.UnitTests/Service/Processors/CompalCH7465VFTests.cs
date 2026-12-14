using System;

using Moq;

using NuciWeb;
using NuciWeb.Automation;

using NUnit.Framework;

using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;

namespace WirelessRouterRebooter.UnitTests.Service.Processors
{
    public sealed class CompalCH7465VFTests
    {
        private Mock<IWebProcessor> webProcessorMock = null!;
        private RouterAccessInfo accessInfo = null!;
        private CompalCH7465VF processor = null!;

        [SetUp]
        public void SetUp()
        {
            webProcessorMock = new Mock<IWebProcessor>();
            accessInfo = new RouterAccessInfo
            {
                Username = "admin",
                Password = "password",
                IpAddress = null
            };
            processor = new CompalCH7465VF(webProcessorMock.Object, accessInfo);
        }

        [Test]
        public void Constructor_SetsBrandNameCorrectly()
        {
            Assert.That(processor.BrandName, Is.EqualTo("Compal"));
        }

        [Test]
        public void Constructor_SetsModelNameCorrectly()
        {
            Assert.That(processor.ModelName, Is.EqualTo("CH7465VF"));
        }

        [Test]
        public void Constructor_SetsDefaultIpAddress_WhenAccessInfoIpIsNull()
        {
            Assert.That(processor.IpAddress, Is.EqualTo("192.168.0.1"));
        }

        [Test]
        public void Constructor_UsesAccessInfoIpAddress_WhenProvided()
        {
            var accessInfo = new RouterAccessInfo { IpAddress = "10.0.0.1" };
            var processor = new CompalCH7465VF(webProcessorMock.Object, accessInfo);
            Assert.That(processor.IpAddress, Is.EqualTo("10.0.0.1"));
        }

        [Test]
        public void LogIn_CallsGoToUrlWithCorrectUrl()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.GoToUrl("http://192.168.0.1/"), Times.Once);
        }

        [Test]
        public void LogIn_CallsWaitWith5000ms()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.Wait(5000), Times.Once);
        }

        [Test]
        public void LogIn_SetsUsernameField()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.SetText(Select.ByName("loginUsername"), "admin"), Times.Once);
        }

        [Test]
        public void LogIn_SetsPasswordField()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.SetText(Select.ByName("loginPassword"), "password"), Times.Once);
        }

        [Test]
        public void LogIn_ClicksLoginButton()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.Click(Select.ById("c_42")), Times.Once);
        }

        [Test]
        public void LogIn_UsesAccessInfoCredentials()
        {
            var accessInfo = new RouterAccessInfo { Username = "user", Password = "pass" };
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.SetText(Select.ByName("loginUsername"), "user"), Times.Once);
            webProcessorMock.Verify(w => w.SetText(Select.ByName("loginPassword"), "pass"), Times.Once);
        }

        [Test]
        public void Reboot_CallsWaitWith5000msInitially()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Wait(5000), Times.Once);
        }

        [Test]
        public void Reboot_ClicksMenuItem1ThreeTimes()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Click(Select.ById("c_mu25")), Times.Exactly(3));
        }

        [Test]
        public void Reboot_Waits250msBetweenMenuItemClicks()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Wait(250), Times.Exactly(6));
        }

        [Test]
        public void Reboot_Waits1000msAfterFirstLoop()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Wait(1000), Times.Once);
        }

        [Test]
        public void Reboot_ClicksMenuItem2ThreeTimes()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Click(Select.ById("c_mu27")), Times.Exactly(3));
        }

        [Test]
        public void Reboot_Waits250msBetweenMenuItemLoops()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Wait(250), Times.Exactly(6));
        }

        [Test]
        public void Reboot_ClicksRebootButton()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Click(Select.ById("c_rr14")), Times.Once);
        }

        [Test]
        public void Reboot_TotalWaitCalls_8()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Wait(It.IsAny<int>()), Times.Exactly(8));
        }

        [Test]
        public void Reboot_TotalClickCalls_7()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Click(It.IsAny<string>()), Times.Exactly(7));
        }

        [Test]
        public void GivenProcessor_WhenLoggingIn_ThenCallsRunInOrderWithoutExtras()
        {
            MockSequence sequence = new();
            webProcessorMock.InSequence(sequence).Setup(w => w.GoToUrl(It.IsAny<string>()));
            webProcessorMock.InSequence(sequence).Setup(w => w.Wait(5000));
            webProcessorMock.InSequence(sequence).Setup(w => w.SetText(Select.ByName("loginUsername"), "admin"));
            webProcessorMock.InSequence(sequence).Setup(w => w.SetText(Select.ByName("loginPassword"), "password"));
            webProcessorMock.InSequence(sequence).Setup(w => w.Click(Select.ById("c_42")));

            processor.LogIn(accessInfo);

            webProcessorMock.Verify(w => w.GoToUrl(It.IsAny<string>()), Times.Once);
            webProcessorMock.Verify(w => w.Wait(It.IsAny<int>()), Times.Once);
            webProcessorMock.Verify(w => w.SetText(It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(2));
        }

        [Test]
        public void GivenProcessor_WhenRebooting_ThenCallsRunInOrderWithoutExtras()
        {
            MockSequence sequence = new();
            webProcessorMock.InSequence(sequence).Setup(w => w.Wait(5000));
            webProcessorMock.InSequence(sequence).Setup(w => w.Click(Select.ById("c_mu25")));
            webProcessorMock.InSequence(sequence).Setup(w => w.Wait(250));
            webProcessorMock.InSequence(sequence).Setup(w => w.Wait(1000));
            webProcessorMock.InSequence(sequence).Setup(w => w.Click(Select.ById("c_mu27")));
            webProcessorMock.InSequence(sequence).Setup(w => w.Click(Select.ById("c_rr14")));

            processor.Reboot();

            webProcessorMock.Verify(w => w.Click(It.IsAny<string>()), Times.Exactly(7));
            webProcessorMock.Verify(w => w.Wait(It.IsAny<int>()), Times.Exactly(8));
        }

        [Test]
        public void GivenGoToUrlFails_WhenLoggingIn_ThenExceptionPropagatesAndNoFurtherCallsHappen()
        {
            InvalidOperationException exception = new("Navigation failed");
            webProcessorMock.Setup(w => w.GoToUrl(It.IsAny<string>())).Throws(exception);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => processor.LogIn(accessInfo));

            Assert.That(thrown, Is.SameAs(exception));
            webProcessorMock.Verify(w => w.SetText(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            webProcessorMock.Verify(w => w.Click(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void GivenClickFails_WhenRebooting_ThenExceptionPropagatesAndRebootButtonIsNotClicked()
        {
            InvalidOperationException exception = new("Click failed");
            webProcessorMock.Setup(w => w.Click(Select.ById("c_mu25"))).Throws(exception);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => processor.Reboot());

            Assert.That(thrown, Is.SameAs(exception));
            webProcessorMock.Verify(w => w.Click(Select.ById("c_rr14")), Times.Never);
        }

        [TestCase("", "")]
        [TestCase("user", "")]
        [TestCase("", "pass")]
        [TestCase("  ", "  ")]
        public void GivenCredentials_WhenLoggingIn_ThenTheyArePassedThroughVerbatim(string username, string password)
        {
            RouterAccessInfo credentials = new() { Username = username, Password = password };

            processor.LogIn(credentials);

            webProcessorMock.Verify(w => w.SetText(Select.ByName("loginUsername"), username), Times.Once);
            webProcessorMock.Verify(w => w.SetText(Select.ByName("loginPassword"), password), Times.Once);
        }
    }
}