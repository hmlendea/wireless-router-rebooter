using NuciLog.Core;

namespace WirelessRouterRebooter.UnitTests.Fakes
{
    public sealed class DummyOperationStatus : OperationStatus
    {
        public DummyOperationStatus(string name)
            : base(name)
        {
        }
    }
}
