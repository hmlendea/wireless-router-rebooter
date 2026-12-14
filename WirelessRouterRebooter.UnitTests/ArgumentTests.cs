using NUnit.Framework;

using NuciCLI.Arguments;

namespace WirelessRouterRebooter.UnitTests
{
    [TestFixture]
    public sealed class ArgumentTests
    {
        [TestCase("username", "The username", false, "admin")]
        [TestCase("password", "The password", false, "admin")]
        [TestCase("ip", "The ip", false, "")]
        [TestCase("router", "The router", false, "ch7465vf")]
        public void GivenValues_WhenConstructingArgument_ThenPropertiesAreRetained(string name, string help, bool isRequired, object defaultValue)
        {
            Argument argument = new(name, help, isRequired, defaultValue);

            Assert.That(argument.Name, Is.EqualTo(name));
            Assert.That(argument.Description, Is.EqualTo(help));
            Assert.That(argument.IsRequired, Is.EqualTo(isRequired));
            Assert.That(argument.DefaultValue, Is.EqualTo(defaultValue));
        }

        [Test]
        public void GivenRequiredArgument_WhenConstructing_ThenRequiredFlagIsRetained()
        {
            Argument argument = new("token", "The token", true, null);

            Assert.That(argument.IsRequired, Is.True);
            Assert.That(argument.DefaultValue, Is.Null);
        }

        [Test]
        public void GivenNonStringDefault_WhenConstructingArgument_ThenDefaultIsRetained()
        {
            Argument argument = new("count", "The count", false, (object)42);

            Assert.That(argument.DefaultValue, Is.EqualTo((object)42));
        }

        [Test]
        public void GivenTwoArguments_WhenCompared_ThenReferenceSemanticsApply()
        {
            Argument first = new("username", "help", false, "admin");
            Argument second = new("username", "help", false, "admin");

            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(first.Equals(second), Is.False);
            Assert.That(first.Equals(first), Is.True);
        }
    }
}
