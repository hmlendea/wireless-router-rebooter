using Moq;

using NuciWeb.Automation;

using NUnit.Framework;

using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;

namespace WirelessRouterRebooter.UnitTests.Service.Processors
{
    [TestFixture]
    public sealed class RouterProcessorTests
    {
        private Mock<IWebProcessor> webProcessorMock = null!;

        [SetUp]
        public void SetUp()
        {
            webProcessorMock = new Mock<IWebProcessor>();
        }

        [TestCase(null, "192.168.0.1")]
        [TestCase("", "192.168.0.1")]
        [TestCase("   ", "192.168.0.1")]
        [TestCase("\t", "192.168.0.1")]
        [TestCase("192.0.2.99", "192.0.2.99")]
        [TestCase(" 192.0.2.99 ", " 192.0.2.99 ")]
        [TestCase("router.example.com", "router.example.com")]
        public void GivenAccessInfo_WhenConstructingAProcessor_ThenIpAddressSelectionIsApplied(string ipAddress, string expected)
        {
            RouterAccessInfo accessInfo = new() { IpAddress = ipAddress };
            CompalCH7465VF processor = new(webProcessorMock.Object, accessInfo);

            Assert.That(processor.IpAddress, Is.EqualTo(expected));
        }

        [Test]
        public void GivenNullAccessInfo_WhenConstructingZte_ThenDefaultIpAddressIsUsed()
        {
            ZteF660 processor = new(webProcessorMock.Object, null);

            Assert.That(processor.IpAddress, Is.EqualTo("192.168.1.1"));
        }

        [Test]
        public void GivenNullAccessInfo_WhenConstructingCompal_ThenDefaultIpAddressIsUsed()
        {
            CompalCH7465VF processor = new(webProcessorMock.Object, null);

            Assert.That(processor.IpAddress, Is.EqualTo("192.168.0.1"));
        }

        [Test]
        public void GivenNullAccessInfo_WhenConstructingTpLink_ThenDefaultIpAddressIsUsed()
        {
            TpLinkMR105Processor processor = new(webProcessorMock.Object, null);

            Assert.That(processor.IpAddress, Is.EqualTo("192.168.0.1"));
        }

        [Test]
        public void GivenAccessInfo_WhenAccessingProcessorProperties_ThenValuesAreStable()
        {
            RouterAccessInfo accessInfo = new() { IpAddress = "192.0.2.55" };
            CompalCH7465VF processor = new(webProcessorMock.Object, accessInfo);

            Assert.That(processor.IpAddress, Is.EqualTo(processor.IpAddress));
            Assert.That(processor.BrandName, Is.EqualTo(processor.BrandName));
            Assert.That(processor.ModelName, Is.EqualTo(processor.ModelName));
        }

        [TestCase("192.168.0.1")]
        [TestCase("198.51.100.7")]
        [TestCase("203.0.113.250")]
        public void GivenCustomIpAddress_WhenConstructingEachProcessor_ThenLogInUsesIt(string ipAddress)
        {
            RouterAccessInfo accessInfo = new() { Username = "admin", Password = "admin", IpAddress = ipAddress };
            CompalCH7465VF compal = new(webProcessorMock.Object, accessInfo);
            TpLinkMR105Processor tpLink = new(webProcessorMock.Object, accessInfo);
            ZteF660 zte = new(webProcessorMock.Object, accessInfo);

            compal.LogIn(accessInfo);
            tpLink.LogIn(accessInfo);
            zte.LogIn(accessInfo);

            webProcessorMock.Verify(w => w.GoToUrl($"http://{ipAddress}/"), Times.Exactly(3));
        }

        [Test]
        public void GivenCustomIpAddress_WhenConstructingZte_ThenRebootUrlUsesIt()
        {
            RouterAccessInfo accessInfo = new() { IpAddress = "198.51.100.44" };
            ZteF660 processor = new(webProcessorMock.Object, accessInfo);

            processor.Reboot();

            webProcessorMock.Verify(w => w.GoToUrl("http://198.51.100.44/getpage.gch?pid=1002&nextpage=manager_dev_conf_t.gch"), Times.Once);
        }

        [Test]
        public void GivenAccessInfo_WhenMutatedAfterConstruction_ThenProcessorIpStaysAtConstructionValue()
        {
            RouterAccessInfo accessInfo = new() { IpAddress = "192.0.2.1" };
            CompalCH7465VF processor = new(webProcessorMock.Object, accessInfo);

            accessInfo.IpAddress = "192.0.2.2";

            Assert.That(processor.IpAddress, Is.EqualTo("192.0.2.1"));
        }
    }
}
