using NuciLog.Core;

namespace WirelessRouterRebooter.UnitTests.Fakes
{
    public sealed class DummyLogInfoKey : LogInfoKey
    {
        public DummyLogInfoKey(string name)
            : base(name)
        {
        }

        public DummyLogInfoKey(string name, bool isSensitive)
            : base(name, isSensitive)
        {
        }
    }
}
