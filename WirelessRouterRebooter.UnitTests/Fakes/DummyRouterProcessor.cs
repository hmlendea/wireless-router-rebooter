using System;

using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;

namespace WirelessRouterRebooter.UnitTests.Fakes
{
    public sealed class DummyRouterProcessor : RouterProcessor
    {
        public DummyRouterProcessor()
            : base("Dummy", "Processor", "198.51.100.1", null)
        {
            LogInException = null;
            RebootException = null;
            LogInCallCount = 0;
            RebootCallCount = 0;
            LastAccessInfo = null;
        }

        public Exception LogInException { get; set; }

        public Exception RebootException { get; set; }

        public int LogInCallCount { get; private set; }

        public int RebootCallCount { get; private set; }

        public RouterAccessInfo LastAccessInfo { get; private set; }

        public override void LogIn(RouterAccessInfo accessInfo)
        {
            LogInCallCount += 1;
            LastAccessInfo = accessInfo;

            if (LogInException is not null)
            {
                throw LogInException;
            }
        }

        public override void Reboot()
        {
            RebootCallCount += 1;

            if (RebootException is not null)
            {
                throw RebootException;
            }
        }
    }
}
