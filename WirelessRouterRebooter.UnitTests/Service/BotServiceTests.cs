using System;
using System.Linq;

using Moq;

using NUnit.Framework;
using NuciLog.Core;
using WirelessRouterRebooter.Logging;
using WirelessRouterRebooter.Service;
using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;
using WirelessRouterRebooter.UnitTests.Fakes;

namespace WirelessRouterRebooter.UnitTests.Service
{
    public sealed class BotServiceTests
    {
        private Mock<IRouterProcessor> _routerProcessorMock = null!;
        private Mock<ILogger> _loggerMock = null!;
        private BotService _botService = null!;
        private RouterAccessInfo _accessInfo = null!;

        [SetUp]
        public void SetUp()
        {
            _routerProcessorMock = new Mock<IRouterProcessor>();
            _loggerMock = new Mock<ILogger>();
            _botService = new BotService(_routerProcessorMock.Object, _loggerMock.Object);
            _accessInfo = new RouterAccessInfo
            {
                Username = "admin",
                Password = "password",
                IpAddress = "192.168.0.1"
            };

            _routerProcessorMock.Setup(p => p.IpAddress).Returns("192.168.0.1");
            _routerProcessorMock.Setup(p => p.BrandName).Returns("TestBrand");
            _routerProcessorMock.Setup(p => p.ModelName).Returns("TestModel");
        }

        [Test]
        public void Run_CallsLogInAndReboot()
        {
            _botService.Run(_accessInfo);
            _routerProcessorMock.Verify(p => p.LogIn(_accessInfo), Times.Once);
            _routerProcessorMock.Verify(p => p.Reboot(), Times.Once);
        }

        [Test]
        public void Run_CallsLogInBeforeReboot()
        {
            var callOrder = 0;
            _routerProcessorMock.Setup(p => p.LogIn(_accessInfo)).Callback(() => callOrder = 1);
            _routerProcessorMock.Setup(p => p.Reboot()).Callback(() => Assert.That(callOrder, Is.EqualTo(1)));
            _botService.Run(_accessInfo);
        }

        [Test]
        public void LogIn_LogsInfoWithCorrectParameters()
        {
            _botService.Run(_accessInfo);
            _loggerMock.Verify(l => l.Info(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.IsAny<LogInfo[]>()), Times.AtLeastOnce);
        }

        [Test]
        public void LogIn_LogsDebugOnSuccess()
        {
            _botService.Run(_accessInfo);
            _loggerMock.Verify(l => l.Debug(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.IsAny<LogInfo[]>()), Times.AtLeastOnce);
        }

        [Test]
        public void LogIn_LogsErrorAndRethrows_OnException()
        {
            var exception = new InvalidOperationException("Login failed");
            _routerProcessorMock.Setup(p => p.LogIn(_accessInfo)).Throws(exception);

            Assert.Throws<InvalidOperationException>(() => _botService.Run(_accessInfo));

            _loggerMock.Verify(l => l.Error(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.IsAny<Exception>(),
                It.IsAny<LogInfo[]>()), Times.AtLeastOnce);
        }

        [Test]
        public void Reboot_LogsInfoWithCorrectParameters()
        {
            _botService.Run(_accessInfo);
            _loggerMock.Verify(l => l.Info(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.IsAny<LogInfo[]>()), Times.AtLeastOnce);
        }

        [Test]
        public void Reboot_LogsDebugOnSuccess()
        {
            _botService.Run(_accessInfo);
            _loggerMock.Verify(l => l.Debug(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.IsAny<LogInfo[]>()), Times.AtLeastOnce);
        }

        [Test]
        public void Reboot_LogsErrorAndRethrows_OnException()
        {
            var exception = new InvalidOperationException("Reboot failed");
            _routerProcessorMock.Setup(p => p.Reboot()).Throws(exception);

            Assert.Throws<InvalidOperationException>(() => _botService.Run(_accessInfo));

            _loggerMock.Verify(l => l.Error(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.IsAny<Exception>(),
                It.IsAny<LogInfo[]>()), Times.AtLeastOnce);
        }

        [Test]
        public void Run_UsesRouterProcessorIpAddress_WhenAccessInfoIpIsNull()
        {
            var accessInfo = new RouterAccessInfo { Username = "admin", Password = "pass", IpAddress = null };
            _routerProcessorMock.Setup(p => p.IpAddress).Returns("10.0.0.1");

            _botService.Run(accessInfo);

            _loggerMock.Verify(l => l.Info(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.IsAny<LogInfo[]>()), Times.AtLeastOnce);
        }

        [Test]
        public void Run_UsesAccessInfoIpAddress_WhenProvided()
        {
            var accessInfo = new RouterAccessInfo { Username = "admin", Password = "pass", IpAddress = "192.168.5.5" };

            _botService.Run(accessInfo);

            _loggerMock.Verify(l => l.Info(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.IsAny<LogInfo[]>()), Times.AtLeastOnce);
        }

        [Test]
        public void GivenAccessInfo_WhenRunning_ThenLogInInfoCarriesTheFullContext()
        {
            _botService.Run(_accessInfo);

            _loggerMock.Verify(l => l.Info(
                It.Is<Operation>(o => o.Name == "LogIn"),
                It.Is<OperationStatus>(s => s.Name == "Started"),
                It.Is<LogInfo[]>(infos => HasLoginInfo(infos, "192.168.0.1", "TestBrand", "TestModel", "admin"))), Times.Once);
        }

        [Test]
        public void GivenAccessInfo_WhenRunning_ThenLogInSuccessCarriesTheFullContext()
        {
            _botService.Run(_accessInfo);

            _loggerMock.Verify(l => l.Debug(
                It.Is<Operation>(o => o.Name == "LogIn"),
                It.Is<OperationStatus>(s => s.Name == "Success"),
                It.Is<LogInfo[]>(infos => infos.Length == 4)), Times.Once);
        }

        [Test]
        public void GivenAccessInfo_WhenRunning_ThenRebootInfoCarriesTheProcessorContext()
        {
            _botService.Run(_accessInfo);

            _loggerMock.Verify(l => l.Info(
                It.Is<Operation>(o => o.Name == "Reboot"),
                It.Is<OperationStatus>(s => s.Name == "Started"),
                It.Is<LogInfo[]>(infos => HasRebootInfo(infos, "192.168.0.1", "TestBrand", "TestModel"))), Times.Once);
        }

        [Test]
        public void GivenAccessInfo_WhenRunning_ThenRebootSuccessCarriesTheProcessorContext()
        {
            _botService.Run(_accessInfo);

            _loggerMock.Verify(l => l.Debug(
                It.Is<Operation>(o => o.Name == "Reboot"),
                It.Is<OperationStatus>(s => s.Name == "Success"),
                It.Is<LogInfo[]>(infos => infos.Length == 3)), Times.Once);
        }

        [Test]
        public void GivenAccessInfo_WhenRunning_ThenEachStageRunsOnceAndLogsFourCalls()
        {
            _botService.Run(_accessInfo);

            _routerProcessorMock.Verify(p => p.LogIn(_accessInfo), Times.Once);
            _routerProcessorMock.Verify(p => p.Reboot(), Times.Once);
            _loggerMock.Verify(l => l.Info(It.IsAny<Operation>(), It.IsAny<OperationStatus>(), It.IsAny<LogInfo[]>()), Times.Exactly(2));
            _loggerMock.Verify(l => l.Debug(It.IsAny<Operation>(), It.IsAny<OperationStatus>(), It.IsAny<LogInfo[]>()), Times.Exactly(2));
            _loggerMock.Verify(l => l.Error(It.IsAny<Operation>(), It.IsAny<OperationStatus>(), It.IsAny<Exception>(), It.IsAny<LogInfo[]>()), Times.Never);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenBlankAccessInfoIp_WhenRunning_ThenProcessorIpIsLogged(string ipAddress)
        {
            RouterAccessInfo accessInfo = new() { Username = "admin", Password = "pass", IpAddress = ipAddress };
            _routerProcessorMock.Setup(p => p.IpAddress).Returns("198.51.100.23");

            _botService.Run(accessInfo);

            _loggerMock.Verify(l => l.Info(
                It.Is<Operation>(o => o.Name == "LogIn"),
                It.IsAny<OperationStatus>(),
                It.Is<LogInfo[]>(infos => HasLoginInfo(infos, "198.51.100.23", "TestBrand", "TestModel", "admin"))), Times.Once);
        }

        [Test]
        public void GivenAccessInfo_WhenRunning_ThenPasswordIsNeverLogged()
        {
            _botService.Run(_accessInfo);

            _loggerMock.Verify(l => l.Info(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.Is<LogInfo[]>(infos => !infos.Any(info => info.Value == "password"))), Times.Exactly(2));
            _loggerMock.Verify(l => l.Debug(
                It.IsAny<Operation>(),
                It.IsAny<OperationStatus>(),
                It.Is<LogInfo[]>(infos => !infos.Any(info => info.Value == "password"))), Times.Exactly(2));
        }

        [Test]
        public void GivenFailingLogIn_WhenRunning_ThenFailureIsLoggedRethrownAndRebootIsSkipped()
        {
            InvalidOperationException exception = new("Login failed");
            _routerProcessorMock.Setup(p => p.LogIn(_accessInfo)).Throws(exception);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => _botService.Run(_accessInfo));

            Assert.That(thrown, Is.SameAs(exception));
            _loggerMock.Verify(l => l.Error(
                It.Is<Operation>(o => o.Name == "LogIn"),
                It.Is<OperationStatus>(s => s.Name == "Failure"),
                It.Is<Exception>(ex => ReferenceEquals(ex, exception)),
                It.Is<LogInfo[]>(infos => HasLoginInfo(infos, "192.168.0.1", "TestBrand", "TestModel", "admin"))), Times.Once);
            _routerProcessorMock.Verify(p => p.Reboot(), Times.Never);
            _loggerMock.Verify(l => l.Info(It.Is<Operation>(o => o.Name == "Reboot"), It.IsAny<OperationStatus>(), It.IsAny<LogInfo[]>()), Times.Never);
        }

        [Test]
        public void GivenFailingReboot_WhenRunning_ThenFailureIsLoggedRethrownAfterSuccessfulLogIn()
        {
            InvalidOperationException exception = new("Reboot failed");
            _routerProcessorMock.Setup(p => p.Reboot()).Throws(exception);

            InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => _botService.Run(_accessInfo));

            Assert.That(thrown, Is.SameAs(exception));
            _routerProcessorMock.Verify(p => p.LogIn(_accessInfo), Times.Once);
            _loggerMock.Verify(l => l.Error(
                It.Is<Operation>(o => o.Name == "Reboot"),
                It.Is<OperationStatus>(s => s.Name == "Failure"),
                It.Is<Exception>(ex => ReferenceEquals(ex, exception)),
                It.Is<LogInfo[]>(infos => HasRebootInfo(infos, "192.168.0.1", "TestBrand", "TestModel"))), Times.Once);
        }

        [TestCase(typeof(ArgumentException))]
        [TestCase(typeof(TimeoutException))]
        public void GivenProcessorThrows_WhenRunning_ThenTheSameExceptionTypePropagates(Type exceptionType)
        {
            Exception exception = (Exception)Activator.CreateInstance(exceptionType, "boom");
            _routerProcessorMock.Setup(p => p.Reboot()).Throws(exception);

            Exception thrown = Assert.Throws(exceptionType, () => _botService.Run(_accessInfo));

            Assert.That(thrown, Is.SameAs(exception));
        }

        [Test]
        public void GivenFailingLogIn_WhenRunningTwice_ThenAccessInfoIsNotMutatedAndSecondRunFailsIdentically()
        {
            InvalidOperationException exception = new("Login failed");
            _routerProcessorMock.Setup(p => p.LogIn(_accessInfo)).Throws(exception);

            Assert.Throws<InvalidOperationException>(() => _botService.Run(_accessInfo));
            Assert.Throws<InvalidOperationException>(() => _botService.Run(_accessInfo));

            Assert.That(_accessInfo.Username, Is.EqualTo("admin"));
            Assert.That(_accessInfo.Password, Is.EqualTo("password"));
            Assert.That(_accessInfo.IpAddress, Is.EqualTo("192.168.0.1"));
            _routerProcessorMock.Verify(p => p.LogIn(_accessInfo), Times.Exactly(2));
            _routerProcessorMock.Verify(p => p.Reboot(), Times.Never);
        }

        [Test]
        public void GivenRealProcessor_WhenRunning_ThenLoginRunsBeforeRebootAndBothRunOnce()
        {
            DummyRouterProcessor processor = new();
            Mock<ILogger> loggerMock = new();
            BotService botService = new(processor, loggerMock.Object);

            botService.Run(_accessInfo);

            Assert.That(processor.LogInCallCount, Is.EqualTo(1));
            Assert.That(processor.RebootCallCount, Is.EqualTo(1));
            Assert.That(processor.LastAccessInfo, Is.SameAs(_accessInfo));
        }

        [Test]
        public void GivenRealProcessorThatFailsLogin_WhenRunning_ThenRebootNeverRuns()
        {
            DummyRouterProcessor processor = new() { LogInException = new InvalidOperationException("login") };
            Mock<ILogger> loggerMock = new();
            BotService botService = new(processor, loggerMock.Object);

            Assert.Throws<InvalidOperationException>(() => botService.Run(_accessInfo));

            Assert.That(processor.LogInCallCount, Is.EqualTo(1));
            Assert.That(processor.RebootCallCount, Is.EqualTo(0));
        }

        [Test]
        public void GivenRealProcessorThatFailsReboot_WhenRunning_ThenLoginStillRanOnce()
        {
            DummyRouterProcessor processor = new() { RebootException = new TimeoutException("reboot") };
            Mock<ILogger> loggerMock = new();
            BotService botService = new(processor, loggerMock.Object);

            Assert.Throws<TimeoutException>(() => botService.Run(_accessInfo));

            Assert.That(processor.LogInCallCount, Is.EqualTo(1));
            Assert.That(processor.RebootCallCount, Is.EqualTo(1));
        }

        [Test]
        public void GivenNullAccessInfo_WhenRunning_ThenNullReferenceExceptionIsThrownBeforeAnyProcessorCall()
        {
            Assert.That(() => _botService.Run(null), Throws.TypeOf<NullReferenceException>());

            _routerProcessorMock.Verify(p => p.LogIn(It.IsAny<RouterAccessInfo>()), Times.Never);
            _routerProcessorMock.Verify(p => p.Reboot(), Times.Never);
        }

        [Test]
        public void GivenRealProcessor_WhenRunningTwice_ThenEachStageRunsTwice()
        {
            DummyRouterProcessor processor = new();
            Mock<ILogger> loggerMock = new();
            BotService botService = new(processor, loggerMock.Object);

            botService.Run(_accessInfo);
            botService.Run(_accessInfo);

            Assert.That(processor.LogInCallCount, Is.EqualTo(2));
            Assert.That(processor.RebootCallCount, Is.EqualTo(2));
        }

        private static bool HasLoginInfo(LogInfo[] infos, string ipAddress, string brandName, string modelName, string username)
        {
            bool hasIpAddress = infos.Any(info => info.Key.Name == "IpAddress" && info.Value == ipAddress);
            bool hasBrandName = infos.Any(info => info.Key.Name == "BrandName" && info.Value == brandName);
            bool hasModelName = infos.Any(info => info.Key.Name == "ModelName" && info.Value == modelName);
            bool hasUsername = infos.Any(info => info.Key.Name == "Username" && info.Value == username);

            return infos.Length == 4 && hasIpAddress && hasBrandName && hasModelName && hasUsername;
        }

        private static bool HasRebootInfo(LogInfo[] infos, string ipAddress, string brandName, string modelName)
        {
            bool hasIpAddress = infos.Any(info => info.Key.Name == "IpAddress" && info.Value == ipAddress);
            bool hasBrandName = infos.Any(info => info.Key.Name == "BrandName" && info.Value == brandName);
            bool hasModelName = infos.Any(info => info.Key.Name == "ModelName" && info.Value == modelName);

            return infos.Length == 3 && hasIpAddress && hasBrandName && hasModelName;
        }
    }
}