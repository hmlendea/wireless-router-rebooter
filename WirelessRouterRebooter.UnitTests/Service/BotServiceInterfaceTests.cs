using System;

using Moq;

using NuciLog.Core;

using NUnit.Framework;

using WirelessRouterRebooter.Service;
using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;
using WirelessRouterRebooter.UnitTests.Fakes;

namespace WirelessRouterRebooter.UnitTests.Service
{
    [TestFixture]
    public sealed class BotServiceInterfaceTests
    {
        [Test]
        public void GivenBotService_WhenViewedThroughInterface_ThenRunPerformsLoginAndReboot()
        {
            Mock<IRouterProcessor> processorMock = new();
            Mock<ILogger> loggerMock = new();
            RouterAccessInfo accessInfo = new() { Username = "admin", Password = "admin" };
            IBotService botService = new BotService(processorMock.Object, loggerMock.Object);

            botService.Run(accessInfo);

            processorMock.Verify(p => p.LogIn(accessInfo), Times.Once);
            processorMock.Verify(p => p.Reboot(), Times.Once);
        }

        [Test]
        public void GivenBotService_WhenConstructedWithNullProcessor_ThenRunThrowsNullReference()
        {
            Mock<ILogger> loggerMock = new();
            BotService botService = new(null, loggerMock.Object);

            Assert.That(() => botService.Run(new RouterAccessInfo()), Throws.TypeOf<NullReferenceException>());
        }

        [Test]
        public void GivenBotService_WhenConstructedWithNullLogger_ThenRunThrowsNullReference()
        {
            DummyRouterProcessor processor = new();
            BotService botService = new(processor, null);

            Assert.That(() => botService.Run(new RouterAccessInfo()), Throws.TypeOf<NullReferenceException>());
        }

        [Test]
        public void GivenBotServiceWithRealProcessor_WhenRun_ThenProcessorReceivesTheSameAccessInfoInstance()
        {
            DummyRouterProcessor processor = new();
            Mock<ILogger> loggerMock = new();
            RouterAccessInfo accessInfo = new() { Username = "DummyUser", Password = "secret" };
            BotService botService = new(processor, loggerMock.Object);

            botService.Run(accessInfo);

            Assert.That(processor.LastAccessInfo, Is.SameAs(accessInfo));
        }
    }
}
