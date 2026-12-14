using System;
using Moq;
using NUnit.Framework;
using NuciWeb;
using NuciWeb.Automation;
using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;

namespace WirelessRouterRebooter.UnitTests.Service.Processors
{
    public sealed class TpLinkMR105ProcessorTests
    {
        private Mock<IWebProcessor> _webProcessorMock = null!;
        private RouterAccessInfo _accessInfo = null!;
        private TpLinkMR105Processor _processor = null!;

        [SetUp]
        public void SetUp()
        {
            _webProcessorMock = new Mock<IWebProcessor>();
            _accessInfo = new RouterAccessInfo
            {
                Username = "admin",
                Password = "password",
                IpAddress = null
            };
            _processor = new TpLinkMR105Processor(_webProcessorMock.Object, _accessInfo);
        }

        [Test]
        public void Constructor_SetsBrandNameCorrectly()
        {
            Assert.That(_processor.BrandName, Is.EqualTo("TP-Link"));
        }

        [Test]
        public void Constructor_SetsModelNameCorrectly()
        {
            Assert.That(_processor.ModelName, Is.EqualTo("MR105"));
        }

        [Test]
        public void Constructor_SetsDefaultIpAddress_WhenAccessInfoIpIsNull()
        {
            Assert.That(_processor.IpAddress, Is.EqualTo("192.168.0.1"));
        }

        [Test]
        public void Constructor_UsesAccessInfoIpAddress_WhenProvided()
        {
            var accessInfo = new RouterAccessInfo { IpAddress = "10.0.0.1" };
            var processor = new TpLinkMR105Processor(_webProcessorMock.Object, accessInfo);
            Assert.That(processor.IpAddress, Is.EqualTo("10.0.0.1"));
        }

        [Test]
        public void LogIn_CallsGoToUrlWithCorrectUrl()
        {
            _processor.LogIn(_accessInfo);
            _webProcessorMock.Verify(w => w.GoToUrl("http://192.168.0.1/"), Times.Once);
        }

        [Test]
        public void LogIn_SetsPasswordField()
        {
            _processor.LogIn(_accessInfo);
            _webProcessorMock.Verify(w => w.SetText(Select.ById("pc-login-password"), "password"), Times.Once);
        }

        [Test]
        public void LogIn_ClicksLoginButton()
        {
            _processor.LogIn(_accessInfo);
            _webProcessorMock.Verify(w => w.Click(Select.ById("pc-login-btn")), Times.Once);
        }

        [Test]
        public void LogIn_WaitsForEitherConfirmButtonOrLtePanel()
        {
            _processor.LogIn(_accessInfo);
            _webProcessorMock.Verify(w => w.WaitForAnyElementToBeVisible(
                Select.ByXPath("//*[@id='alert-container']/div/div[@class='position-center-left']/div/div[@class='msg-btn-container']/div/div[2]/button"),
                Select.ById("lte_panel")), Times.Once);
        }

        [Test]
        public void LogIn_ClicksConfirmButton_WhenVisible()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(true);
            _processor.LogIn(_accessInfo);
            _webProcessorMock.Verify(w => w.Click(Select.ByXPath("//*[@id='alert-container']/div/div[@class='position-center-left']/div/div[@class='msg-btn-container']/div/div[2]/button")), Times.Once);
            _webProcessorMock.Verify(w => w.WaitForAllElementsToBeVisible(Select.ById("lte_panel")), Times.Once);
        }

        [Test]
        public void LogIn_SkipsConfirmButton_WhenNotVisible()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(false);
            _processor.LogIn(_accessInfo);
            _webProcessorMock.Verify(w => w.Click(It.Is<string>(s => s.Contains("alert-container"))), Times.Never);
            _webProcessorMock.Verify(w => w.WaitForAllElementsToBeVisible(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void LogIn_UsesAccessInfoPassword()
        {
            var accessInfo = new RouterAccessInfo { Password = "custompass" };
            _processor.LogIn(accessInfo);
            _webProcessorMock.Verify(w => w.SetText(Select.ById("pc-login-password"), "custompass"), Times.Once);
        }

        [Test]
        public void Reboot_ClicksRebootIcon()
        {
            _processor.Reboot();
            _webProcessorMock.Verify(w => w.Click(Select.ByXPath("//*[@id='topReboot']/span[@class='icon']")), Times.Once);
        }

        [Test]
        public void Reboot_ClicksConfirmButton_WhenTheConfirmDialogIsVisible()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(true);
            _processor.Reboot();
            _webProcessorMock.Verify(w => w.Click(Select.ByXPath("(//*[@id='alert-container']//button[not(@disabled)])[last()]")), Times.Once);
            _webProcessorMock.Verify(w => w.AcceptAlert(), Times.Never);
        }

        [Test]
        public void Reboot_AcceptsTheAlert_WhenTheConfirmDialogIsNotVisible()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(false);
            _processor.Reboot();
            _webProcessorMock.Verify(w => w.AcceptAlert(), Times.Once);
            _webProcessorMock.Verify(w => w.Click(It.Is<string>(s => s.Contains("alert-container"))), Times.Never);
        }

        [Test]
        public void Reboot_Waits5Seconds()
        {
            _processor.Reboot();
            _webProcessorMock.Verify(w => w.Wait(TimeSpan.FromSeconds(5)), Times.Exactly(2));
        }

        [Test]
        public void Reboot_TotalClickCalls_2_WhenTheConfirmDialogIsVisible()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(true);
            _processor.Reboot();
            _webProcessorMock.Verify(w => w.Click(It.IsAny<string>()), Times.Exactly(2));
        }

        [Test]
        public void Reboot_TotalClickCalls_1_WhenTheConfirmDialogIsNotVisible()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(false);
            _processor.Reboot();
            _webProcessorMock.Verify(w => w.Click(It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void GivenProcessor_WhenLoggingInWithoutConfirmDialog_ThenCallsRunInOrderWithoutExtras()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(false);
            MockSequence sequence = new();
            _webProcessorMock.InSequence(sequence).Setup(w => w.GoToUrl(It.IsAny<string>()));
            _webProcessorMock.InSequence(sequence).Setup(w => w.SetText(Select.ById("pc-login-password"), "password"));
            _webProcessorMock.InSequence(sequence).Setup(w => w.Click(Select.ById("pc-login-btn")));
            _webProcessorMock.InSequence(sequence).Setup(w => w.WaitForAnyElementToBeVisible(It.IsAny<string>(), It.IsAny<string>()));

            _processor.LogIn(_accessInfo);

            _webProcessorMock.Verify(w => w.SetText(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _webProcessorMock.Verify(w => w.Click(It.IsAny<string>()), Times.Once);
            _webProcessorMock.Verify(w => w.WaitForAllElementsToBeVisible(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void GivenProcessor_WhenLoggingInWithConfirmDialog_ThenTheDialogIsClickedBeforeThePanelWait()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(true);
            MockSequence sequence = new();
            _webProcessorMock.InSequence(sequence).Setup(w => w.Click(It.IsAny<string>()));
            _webProcessorMock.InSequence(sequence).Setup(w => w.WaitForAllElementsToBeVisible(It.IsAny<string>()));

            _processor.LogIn(_accessInfo);

            _webProcessorMock.Verify(w => w.Click(It.IsAny<string>()), Times.Exactly(2));
            _webProcessorMock.Verify(w => w.WaitForAllElementsToBeVisible(It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void GivenVisibilityProbe_WhenLoggingIn_ThenTheConfirmDialogIsProbedExactlyOnce()
        {
            _processor.LogIn(_accessInfo);

            _webProcessorMock.Verify(w => w.IsElementVisible(It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void GivenVisibilityProbe_WhenRebooting_ThenTheConfirmDialogIsProbedExactlyOnce()
        {
            _processor.Reboot();

            _webProcessorMock.Verify(w => w.IsElementVisible(It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void GivenProcessor_WhenRebootingWithConfirmDialog_ThenWaitsBracketTheInteraction()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(Select.ByXPath("(//*[@id='alert-container']//button[not(@disabled)])[last()]"))).Returns(true);
            MockSequence sequence = new();
            _webProcessorMock.InSequence(sequence).Setup(w => w.Click(Select.ByXPath("//*[@id='topReboot']/span[@class='icon']")));
            _webProcessorMock.InSequence(sequence).Setup(w => w.Wait(TimeSpan.FromSeconds(5)));
            _webProcessorMock.InSequence(sequence).Setup(w => w.Click(It.IsAny<string>()));
            _webProcessorMock.InSequence(sequence).Setup(w => w.Wait(TimeSpan.FromSeconds(5)));

            _processor.Reboot();

            _webProcessorMock.Verify(w => w.AcceptAlert(), Times.Never);
        }

        [Test]
        public void GivenProcessor_WhenRebootingWithoutConfirmDialog_ThenWaitsBracketTheInteraction()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(false);
            MockSequence sequence = new();
            _webProcessorMock.InSequence(sequence).Setup(w => w.Click(Select.ByXPath("//*[@id='topReboot']/span[@class='icon']")));
            _webProcessorMock.InSequence(sequence).Setup(w => w.Wait(TimeSpan.FromSeconds(5)));
            _webProcessorMock.InSequence(sequence).Setup(w => w.IsElementVisible(It.IsAny<string>()));
            _webProcessorMock.InSequence(sequence).Setup(w => w.AcceptAlert());
            _webProcessorMock.InSequence(sequence).Setup(w => w.Wait(TimeSpan.FromSeconds(5)));

            _processor.Reboot();

            _webProcessorMock.Verify(w => w.Click(It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void GivenRebootIconClickFails_WhenRebooting_ThenExceptionPropagatesAndNoConfirmationHappens()
        {
            InvalidOperationException exception = new("Click failed");
            _webProcessorMock.Setup(w => w.Click(Select.ByXPath("//*[@id='topReboot']/span[@class='icon']"))).Throws(exception);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => _processor.Reboot());

            Assert.That(thrown, Is.SameAs(exception));
            _webProcessorMock.Verify(w => w.AcceptAlert(), Times.Never);
            _webProcessorMock.Verify(w => w.IsElementVisible(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void GivenAcceptAlertFails_WhenRebooting_ThenExceptionPropagates()
        {
            _webProcessorMock.Setup(w => w.IsElementVisible(It.IsAny<string>())).Returns(false);
            InvalidOperationException exception = new("No alert");
            _webProcessorMock.Setup(w => w.AcceptAlert()).Throws(exception);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => _processor.Reboot());

            Assert.That(thrown, Is.SameAs(exception));
        }

        [Test]
        public void GivenGoToUrlFails_WhenLoggingIn_ThenNoPasswordIsEntered()
        {
            InvalidOperationException exception = new("Navigation failed");
            _webProcessorMock.Setup(w => w.GoToUrl(It.IsAny<string>())).Throws(exception);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => _processor.LogIn(_accessInfo));

            Assert.That(thrown, Is.SameAs(exception));
            _webProcessorMock.Verify(w => w.SetText(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [TestCase("")]
        [TestCase("  ")]
        [TestCase("solaire_of_astora!")]
        public void GivenPassword_WhenLoggingIn_ThenItIsPassedThroughVerbatim(string password)
        {
            RouterAccessInfo credentials = new() { Password = password };

            _processor.LogIn(credentials);

            _webProcessorMock.Verify(w => w.SetText(Select.ById("pc-login-password"), password), Times.Once);
        }
    }
}
