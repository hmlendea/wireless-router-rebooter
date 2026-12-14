using System;

using NUnit.Framework;

using NuciLog.Core;

using WirelessRouterRebooter.Logging;

namespace WirelessRouterRebooter.UnitTests.Logging
{
    [TestFixture]
    public sealed class LogMessageBuilderTests
    {
        private static readonly LogInfo[] EmptyInfos = Array.Empty<LogInfo>();

        [Test]
        public void GivenAllParts_WhenBuilding_ThenEverySegmentIsPresent()
        {
            LogInfo[] infos = [new LogInfo(MyLogInfoKey.IpAddress, "192.0.2.1")];

            string result = LogMessageBuilder.Build(
                Operation.StartUp,
                OperationStatus.Started,
                "msg",
                null,
                infos);

            Assert.That(result, Is.EqualTo("Operation＝StartUp͵OperationStatus＝STARTED͵Message＝msg͵IpAddress＝192.0.2.1"));
        }

        [Test]
        public void GivenNoLogInfos_WhenBuilding_ThenOnlyCoreSegmentsRemain()
        {
            string result = LogMessageBuilder.Build(
                Operation.StartUp,
                OperationStatus.Started,
                "msg",
                null,
                EmptyInfos);

            Assert.That(result, Is.EqualTo("Operation＝StartUp͵OperationStatus＝STARTED͵Message＝msg"));
        }

        [Test]
        public void GivenNullLogInfos_WhenBuilding_ThenOnlyCoreSegmentsRemain()
        {
            string result = LogMessageBuilder.Build(
                Operation.StartUp,
                OperationStatus.Started,
                "msg",
                null,
                null);

            Assert.That(result, Is.EqualTo("Operation＝StartUp͵OperationStatus＝STARTED͵Message＝msg"));
        }

        [Test]
        public void GivenEmptyMessage_WhenBuilding_ThenMessageSegmentIsOmitted()
        {
            LogInfo[] infos = [new LogInfo(MyLogInfoKey.IpAddress, "192.0.2.1")];

            string result = LogMessageBuilder.Build(
                Operation.StartUp,
                OperationStatus.Started,
                "",
                null,
                infos);

            Assert.That(result, Does.Not.Contain("Message"));
            Assert.That(result, Does.Contain("IpAddress＝192.0.2.1"));
        }

        [Test]
        public void GivenNullMessage_WhenBuilding_ThenMessageSegmentIsOmitted()
        {
            string result = LogMessageBuilder.Build(
                Operation.StartUp,
                OperationStatus.Started,
                null,
                null,
                EmptyInfos);

            Assert.That(result, Does.Not.Contain("Message"));
        }

        [Test]
        public void GivenNullOperation_WhenBuilding_ThenOperationSegmentIsOmitted()
        {
            string result = LogMessageBuilder.Build(
                null,
                OperationStatus.Started,
                "m",
                null,
                EmptyInfos);

            Assert.That(result, Does.StartWith("OperationStatus"));
            Assert.That(result, Does.Contain("OperationStatus＝STARTED"));
        }

        [Test]
        public void GivenNullStatus_WhenBuilding_ThenStatusSegmentIsOmitted()
        {
            string result = LogMessageBuilder.Build(
                Operation.StartUp,
                null,
                "m",
                null,
                EmptyInfos);

            Assert.That(result, Does.Not.Contain("OperationStatus"));
            Assert.That(result, Does.Contain("Operation＝StartUp"));
        }

        [Test]
        public void GivenAllNull_WhenBuilding_ThenTheResultIsEmpty()
        {
            string result = LogMessageBuilder.Build(null, null, null, null, null);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void GivenException_WhenBuilding_ThenExceptionSegmentsAreAppended()
        {
            LogInfo[] infos = [new LogInfo(MyLogInfoKey.IpAddress, "192.0.2.1")];

            string result = LogMessageBuilder.Build(
                Operation.StartUp,
                OperationStatus.Failure,
                "m",
                new InvalidOperationException("boom"),
                infos);

            Assert.That(result, Does.Contain("Exception＝System.InvalidOperationException"));
            Assert.That(result, Does.Contain("ExceptionMessage＝boom"));
        }

        [TestCase("Started", "STARTED")]
        [TestCase("Success", "SUCCESS")]
        [TestCase("Failure", "FAILURE")]
        [TestCase("InProgress", "INPROGRESS")]
        [TestCase("Unknown", "UNKNOWN")]
        public void GivenStatus_WhenBuilding_ThenItsNameIsUpperCased(string statusName, string expected)
        {
            OperationStatus status = GetStatusByName(statusName);

            string result = LogMessageBuilder.Build(
                Operation.StartUp,
                status,
                "m",
                null,
                EmptyInfos);

            Assert.That(result, Does.Contain("OperationStatus＝" + expected));
        }

        [Test]
        public void GivenCustomOperation_WhenBuilding_ThenItsNameIsUsed()
        {
            string result = LogMessageBuilder.Build(
                MyOperation.LogIn,
                OperationStatus.Started,
                "m",
                null,
                EmptyInfos);

            Assert.That(result, Does.Contain("Operation＝LogIn"));
        }

        [Test]
        public void GivenSeveralLogInfos_WhenBuilding_ThenSegmentsFollowInOrder()
        {
            LogInfo[] infos =
            [
                new LogInfo(MyLogInfoKey.IpAddress, "192.0.2.1"),
                new LogInfo(MyLogInfoKey.Username, "DummyUser")
            ];

            string result = LogMessageBuilder.Build(
                Operation.StartUp,
                OperationStatus.Started,
                "m",
                null,
                infos);

            Assert.That(result, Does.EndWith("IpAddress＝192.0.2.1͵Username＝DummyUser"));
        }

        private static OperationStatus GetStatusByName(string name)
        {
            OperationStatus status = OperationStatus.Started;

            if (name == "Success")
            {
                status = OperationStatus.Success;
            }
            else if (name == "Failure")
            {
                status = OperationStatus.Failure;
            }
            else if (name == "InProgress")
            {
                status = OperationStatus.InProgress;
            }
            else if (name == "Unknown")
            {
                status = OperationStatus.Unknown;
            }

            return status;
        }
    }
}
