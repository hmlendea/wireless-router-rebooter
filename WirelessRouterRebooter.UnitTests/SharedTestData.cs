using System;

using NuciCLI.Arguments;

using WirelessRouterRebooter.Service.Models;

namespace WirelessRouterRebooter.UnitTests
{
    public static class SharedTestData
    {
        public static readonly string[] EmptyArguments = Array.Empty<string>();

        public static string DefaultUsername => "admin";

        public static string DefaultPassword => "admin";

        public static string CustomUsername => "DummyUser";

        public static string CustomPassword => "solaire_of_astora!";

        public static string CustomIpAddress => "10.0.0.1";

        public static string SecondaryIpAddress => "192.168.5.5";

        public static string DefaultIpAddress => "192.168.0.1";

        public static string ZteDefaultIpAddress => "192.168.1.1";

        public static string CompalBrandName => "Compal";

        public static string CompalModelName => "CH7465VF";

        public static string TpLinkBrandName => "TP-Link";

        public static string TpLinkModelName => "MR105";

        public static string ZteBrandName => "ZTE";

        public static string ZteModelName => "F660";

        public static string[] RouterKeys => new[] { "username", "password", "ip", "router" };

        public static RouterAccessInfo BuildAccessInfo(string username, string password, string ipAddress)
            => new()
            {
                Username = username,
                Password = password,
                IpAddress = ipAddress
            };

        public static RouterAccessInfo BuildDefaultAccessInfo()
            => BuildAccessInfo(DefaultUsername, DefaultPassword, null);

        public static ArgumentParser BuildRouterParser()
        {
            ArgumentParser parser = new();
            parser.AddArgument("username", "The username for the router login", false, "admin");
            parser.AddArgument("password", "The password for the router login", false, "admin");
            parser.AddArgument("ip", "The custom router IP address", false, "");
            parser.AddArgument("router", "The router model (ch7465vf, f660, tl-mr105)", false, "ch7465vf");
            return parser;
        }
    }
}
