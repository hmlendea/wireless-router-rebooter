using Moq;

using NuciWeb;
using NuciWeb.Automation;

using NUnit.Framework;

using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;

namespace WirelessRouterRebooter.UnitTests.Service.Processors
{
    [TestFixture]
    public sealed class RouterProcessorInterfaceTests
    {
        private Mock<IWebProcessor> webProcessorMock = null!;
        private RouterAccessInfo accessInfo = null!;

        [SetUp]
        public void SetUp()
        {
            webProcessorMock = new Mock<IWebProcessor>();
            accessInfo = new RouterAccessInfo
            {
                Username = "admin",
                Password = "admin",
                IpAddress = null
            };
        }

        [Test]
        public void GivenProcessors_WhenViewedThroughInterface_ThenContractIsSatisfied()
        {
            IRouterProcessor compal = new CompalCH7465VF(webProcessorMock.Object, accessInfo);
            IRouterProcessor tpLink = new TpLinkMR105Processor(webProcessorMock.Object, accessInfo);
            IRouterProcessor zte = new ZteF660(webProcessorMock.Object, accessInfo);

            Assert.That(compal.BrandName, Is.EqualTo("Compal"));
            Assert.That(tpLink.BrandName, Is.EqualTo("TP-Link"));
            Assert.That(zte.BrandName, Is.EqualTo("ZTE"));
            Assert.That(compal.ModelName, Is.EqualTo("CH7465VF"));
            Assert.That(tpLink.ModelName, Is.EqualTo("MR105"));
            Assert.That(zte.ModelName, Is.EqualTo("F660"));
            Assert.That(compal.IpAddress, Is.EqualTo("192.168.0.1"));
            Assert.That(tpLink.IpAddress, Is.EqualTo("192.168.0.1"));
            Assert.That(zte.IpAddress, Is.EqualTo("192.168.1.1"));
        }

        [Test]
        public void GivenProcessors_WhenDrivenThroughInterface_ThenLogInAndRebootRun()
        {
            IRouterProcessor[] processors =
            [
                new CompalCH7465VF(webProcessorMock.Object, accessInfo),
                new TpLinkMR105Processor(webProcessorMock.Object, accessInfo),
                new ZteF660(webProcessorMock.Object, accessInfo)
            ];

            foreach (IRouterProcessor processor in processors)
            {
                processor.LogIn(accessInfo);
                processor.Reboot();
            }

            webProcessorMock.Verify(w => w.GoToUrl(It.IsAny<string>()), Times.AtLeast(3));
        }

        [Test]
        public void GivenProcessor_WhenViewedThroughInterface_ThenRuntimeTypeIsPreserved()
        {
            IRouterProcessor processor = new ZteF660(webProcessorMock.Object, accessInfo);

            Assert.That(processor.GetType().FullName, Is.EqualTo("WirelessRouterRebooter.Service.Processors.ZteF660"));
            Assert.That(processor, Is.InstanceOf<RouterProcessor>());
        }

        [Test]
        public void GivenProcessor_WhenNullWebProcessorIsUsed_ThenLogInThrows()
        {
            CompalCH7465VF processor = new(null, accessInfo);

            Assert.That(() => processor.LogIn(accessInfo), Throws.TypeOf<System.NullReferenceException>());
        }

        [TestCase(null, null)]
        [TestCase("", "")]
        [TestCase("user", "")]
        [TestCase("", "pass")]
        public void GivenCredentials_WhenLoggingIn_ThenNullAndEmptyValuesPassThrough(string username, string password)
        {
            RouterAccessInfo credentials = new() { Username = username, Password = password };
            ZteF660 processor = new(webProcessorMock.Object, accessInfo);

            processor.LogIn(credentials);

            webProcessorMock.Verify(w => w.SetText(Select.ById("Frm_Username"), username), Times.Once);
            webProcessorMock.Verify(w => w.SetText(Select.ById("Frm_Password"), password), Times.Once);
        }
    }
}
