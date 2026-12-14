using System;

using Moq;

using NUnit.Framework;

using NuciWeb;
using NuciWeb.Automation;

using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;

namespace WirelessRouterRebooter.UnitTests.Service.Processors
{
    public sealed class ZteF660Tests
    {
        private Mock<IWebProcessor> webProcessorMock = null!;
        private RouterAccessInfo accessInfo = null!;
        private ZteF660 processor = null!;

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
            processor = new ZteF660(webProcessorMock.Object, accessInfo);
        }

        [Test]
        public void Constructor_SetsBrandNameCorrectly()
        {
            Assert.That(processor.BrandName, Is.EqualTo("ZTE"));
        }

        [Test]
        public void Constructor_SetsModelNameCorrectly()
        {
            Assert.That(processor.ModelName, Is.EqualTo("F660"));
        }

        [Test]
        public void Constructor_SetsDefaultIpAddress_WhenAccessInfoIpIsNull()
        {
            Assert.That(processor.IpAddress, Is.EqualTo("192.168.1.1"));
        }

        [Test]
        public void Constructor_UsesAccessInfoIpAddress_WhenProvided()
        {
            var accessInfo = new RouterAccessInfo { IpAddress = "10.0.0.1" };
            var processor = new ZteF660(webProcessorMock.Object, accessInfo);
            Assert.That(processor.IpAddress, Is.EqualTo("10.0.0.1"));
        }

        [Test]
        public void LogIn_CallsGoToUrlWithCorrectUrl()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.GoToUrl("http://192.168.1.1/"), Times.Once);
        }

        [Test]
        public void LogIn_SetsUsernameField()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.SetText(Select.ById("Frm_Username"), "admin"), Times.Once);
        }

        [Test]
        public void LogIn_SetsPasswordField()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.SetText(Select.ById("Frm_Password"), "password"), Times.Once);
        }

        [Test]
        public void LogIn_ClicksLoginButton()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.Click(Select.ById("LoginId")), Times.Once);
        }

        [Test]
        public void LogIn_WaitsForLoginElementToDisappear()
        {
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.WaitForElementToDisappear(Select.ById("LoginId")), Times.Once);
        }

        [Test]
        public void LogIn_UsesAccessInfoCredentials()
        {
            var accessInfo = new RouterAccessInfo { Username = "user", Password = "pass" };
            processor.LogIn(accessInfo);
            webProcessorMock.Verify(w => w.SetText(Select.ById("Frm_Username"), "user"), Times.Once);
            webProcessorMock.Verify(w => w.SetText(Select.ById("Frm_Password"), "pass"), Times.Once);
        }

        [Test]
        public void Reboot_CallsGoToUrlWithRebootPage()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.GoToUrl("http://192.168.1.1/getpage.gch?pid=1002&nextpage=manager_dev_conf_t.gch"), Times.Once);
        }

        [Test]
        public void Reboot_ClicksSubmitButton()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Click(Select.ById("Submit1")), Times.Once);
        }

        [Test]
        public void Reboot_AcceptsAlert()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.AcceptAlert(), Times.Once);
        }

        [Test]
        public void Reboot_Waits3Seconds()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Wait(TimeSpan.FromSeconds(3)), Times.Once);
        }

        [Test]
        public void Reboot_TotalGoToUrlCalls_1()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.GoToUrl(It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void Reboot_TotalClickCalls_1()
        {
            processor.Reboot();
            webProcessorMock.Verify(w => w.Click(It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void GivenProcessor_WhenLoggingIn_ThenCallsRunInOrderWithoutExtras()
        {
            MockSequence sequence = new();
            webProcessorMock.InSequence(sequence).Setup(w => w.GoToUrl(It.IsAny<string>()));
            webProcessorMock.InSequence(sequence).Setup(w => w.SetText(Select.ById("Frm_Username"), "admin"));
            webProcessorMock.InSequence(sequence).Setup(w => w.SetText(Select.ById("Frm_Password"), "password"));
            webProcessorMock.InSequence(sequence).Setup(w => w.Click(Select.ById("LoginId")));
            webProcessorMock.InSequence(sequence).Setup(w => w.WaitForElementToDisappear(Select.ById("LoginId")));

            processor.LogIn(accessInfo);

            webProcessorMock.Verify(w => w.SetText(It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(2));
        }

        [Test]
        public void GivenProcessor_WhenRebooting_ThenCallsRunInOrderWithoutExtras()
        {
            MockSequence sequence = new();
            webProcessorMock.InSequence(sequence).Setup(w => w.GoToUrl(It.IsAny<string>()));
            webProcessorMock.InSequence(sequence).Setup(w => w.Click(Select.ById("Submit1")));
            webProcessorMock.InSequence(sequence).Setup(w => w.AcceptAlert());
            webProcessorMock.InSequence(sequence).Setup(w => w.Wait(TimeSpan.FromSeconds(3)));

            processor.Reboot();

            webProcessorMock.Verify(w => w.GoToUrl(It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void GivenAcceptAlertFails_WhenRebooting_ThenExceptionPropagatesAndFinalWaitIsSkipped()
        {
            InvalidOperationException exception = new("Alert failed");
            webProcessorMock.Setup(w => w.AcceptAlert()).Throws(exception);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => processor.Reboot());

            Assert.That(thrown, Is.SameAs(exception));
            webProcessorMock.Verify(w => w.Wait(It.IsAny<TimeSpan>()), Times.Never);
        }

        [Test]
        public void GivenGoToUrlFails_WhenLoggingIn_ThenNoCredentialsAreEntered()
        {
            InvalidOperationException exception = new("Navigation failed");
            webProcessorMock.Setup(w => w.GoToUrl(It.IsAny<string>())).Throws(exception);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => processor.LogIn(accessInfo));

            Assert.That(thrown, Is.SameAs(exception));
            webProcessorMock.Verify(w => w.SetText(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [TestCase("", "")]
        [TestCase("user", "")]
        [TestCase("", "pass")]
        [TestCase("  ", "  ")]
        public void GivenCredentials_WhenLoggingIn_ThenTheyArePassedThroughVerbatim(string username, string password)
        {
            RouterAccessInfo credentials = new() { Username = username, Password = password };

            processor.LogIn(credentials);

            webProcessorMock.Verify(w => w.SetText(Select.ById("Frm_Username"), username), Times.Once);
            webProcessorMock.Verify(w => w.SetText(Select.ById("Frm_Password"), password), Times.Once);
        }
    }
}