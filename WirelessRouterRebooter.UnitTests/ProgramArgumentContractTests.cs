using System;

using NUnit.Framework;

using NuciCLI.Arguments;

namespace WirelessRouterRebooter.UnitTests
{
    [TestFixture]
    public sealed class ProgramArgumentContractTests
    {
        [TestCase("--router", "ch7465vf")]
        [TestCase("--router", "f660")]
        [TestCase("--router", "tl-mr105")]
        [TestCase("--router", "CH7465VF")]
        [TestCase("--router", "F660")]
        [TestCase("--router", "TL-MR105")]
        [TestCase("--router", "Ch7465Vf")]
        public void GivenRouterArgument_WhenParsing_ThenValueIsAcceptedVerbatim(string key, string value)
        {
            ArgumentsCollection arguments = SharedTestData.BuildRouterParser().ParseArgs(new[] { key, value });

            Assert.That(arguments.Get<string>("router"), Is.EqualTo(value));
        }

        [TestCase("ch7465vf")]
        [TestCase("f660")]
        [TestCase("tl-mr105")]
        public void GivenNoArguments_WhenParsing_ThenDefaultsAreProvided(string router)
        {
            ArgumentsCollection arguments = SharedTestData.BuildRouterParser().ParseArgs(SharedTestData.EmptyArguments);

            Assert.That(arguments.Get<string>("username"), Is.EqualTo("admin"));
            Assert.That(arguments.Get<string>("password"), Is.EqualTo("admin"));
            Assert.That(arguments.Get<string>("ip"), Is.Empty);
            Assert.That(arguments.Get<string>("router"), Is.EqualTo("ch7465vf"));
            Assert.That(arguments.Has("router"), Is.True);
            Assert.That(arguments.Has(router), Is.False);
        }

        [Test]
        public void GivenRepeatedRouterArguments_WhenParsing_ThenTheLastValueWins()
        {
            ArgumentsCollection arguments = SharedTestData.BuildRouterParser().ParseArgs(new[] { "--router", "f660", "--router", "tl-mr105" });

            Assert.That(arguments.Get<string>("router"), Is.EqualTo("tl-mr105"));
        }

        [TestCase("CH7465VF", "ch7465vf")]
        [TestCase("F660", "f660")]
        [TestCase("TL-MR105", "tl-mr105")]
        [TestCase("Ch7465Vf", "ch7465vf")]
        public void GivenMixedCaseRouterArgument_WhenLowered_ThenCanonicalKeyIsProduced(string value, string expected)
        {
            Assert.That(value.ToLowerInvariant(), Is.EqualTo(expected));
        }

        [TestCase("invalid")]
        [TestCase("f600")]
        [TestCase("tl-mr104")]
        [TestCase("ch7465vf ")]
        [TestCase(" f660")]
        [TestCase("CH7465VF-")]
        [TestCase("mr105")]
        [TestCase("unknown")]
        public void GivenUnsupportedRouterArgument_WhenValidated_ThenValidationReturnsFalse(string value)
        {
            Assert.That(IsSupportedDevice(value.ToLowerInvariant()), Is.False);
        }

        [Test]
        public void GivenNonEmptyIpArgument_WhenParsing_ThenItIsRetainedVerbatim()
        {
            ArgumentsCollection arguments = SharedTestData.BuildRouterParser().ParseArgs(new[] { "--ip", "203.0.113.9" });

            Assert.That(arguments.Get<string>("ip"), Is.EqualTo("203.0.113.9"));
        }

        [TestCase("DummyUser")]
        [TestCase("solaire_of_astora")]
        [TestCase("IlarionPintilie")]
        public void GivenUsernameArgument_WhenParsing_ThenItIsRetainedVerbatim(string username)
        {
            ArgumentsCollection arguments = SharedTestData.BuildRouterParser().ParseArgs(new[] { "--username", username });

            Assert.That(arguments.Get<string>("username"), Is.EqualTo(username));
        }

        [TestCase("something")]
        [TestCase("different")]
        public void GivenUnregisteredArgument_WhenParsing_ThenArgumentExceptionIsThrown(string argumentName)
        {
            ArgumentParser parser = SharedTestData.BuildRouterParser();

            Assert.That(
                () => parser.ParseArgs(new[] { "--" + argumentName }),
                Throws.TypeOf<ArgumentException>());
        }

        [TestCase("USERNAME")]
        [TestCase("Username")]
        [TestCase("uSERNAME")]
        public void GivenMiscasedRegisteredArgument_WhenParsing_ThenArgumentExceptionIsThrown(string suffix)
        {
            ArgumentParser parser = SharedTestData.BuildRouterParser();

            Assert.That(
                () => parser.ParseArgs(new[] { "--" + suffix, "value" }),
                Throws.TypeOf<ArgumentException>());
        }

        [TestCase("username")]
        [TestCase("router")]
        public void GivenSingleDashArgument_WhenParsing_ThenArgumentExceptionIsThrown(string argumentName)
        {
            ArgumentParser parser = SharedTestData.BuildRouterParser();

            Assert.That(
                () => parser.ParseArgs(new[] { "-" + argumentName, "value" }),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void GivenPositionalArgument_WhenParsing_ThenArgumentExceptionIsThrown()
        {
            ArgumentParser parser = SharedTestData.BuildRouterParser();

            Assert.That(
                () => parser.ParseArgs(new[] { "stray" }),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void GivenKeyWithoutValue_WhenParsing_ThenArgumentNullExceptionIsThrown()
        {
            ArgumentParser parser = SharedTestData.BuildRouterParser();

            Assert.That(
                () => parser.ParseArgs(new[] { "--router" }),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void GivenNullArgumentArray_WhenParsing_ThenArgumentNullExceptionIsThrown()
        {
            ArgumentParser parser = SharedTestData.BuildRouterParser();

            Assert.That(
                () => parser.ParseArgs(null),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void GivenCollection_WhenReadingMissingKey_ThenKeyNotFoundExceptionIsThrown()
        {
            ArgumentsCollection arguments = SharedTestData.BuildRouterParser().ParseArgs(SharedTestData.EmptyArguments);

            Assert.That(() => arguments.Get<string>("missing"), Throws.TypeOf<System.Collections.Generic.KeyNotFoundException>());
        }

        [Test]
        public void GivenCollection_WhenCheckingPresence_ThenHasReflectsRegisteredKeys()
        {
            ArgumentsCollection arguments = SharedTestData.BuildRouterParser().ParseArgs(SharedTestData.EmptyArguments);

            Assert.That(arguments.Has("username"), Is.True);
            Assert.That(arguments.Has("password"), Is.True);
            Assert.That(arguments.Has("ip"), Is.True);
            Assert.That(arguments.Has("router"), Is.True);
            Assert.That(arguments.Has("missing"), Is.False);
        }

        [Test]
        public void GivenCollection_WhenIterating_ThenItemAccessMatchesGet()
        {
            ArgumentsCollection arguments = SharedTestData.BuildRouterParser().ParseArgs(new[] { "--username", "DummyUser" });

            object item = arguments["username"];

            Assert.That(item, Is.EqualTo("DummyUser"));
            Assert.That(arguments.Get<string>("username"), Is.EqualTo(item));
        }

        private static bool IsSupportedDevice(string device)
            => device == "ch7465vf" || device == "f660" || device == "tl-mr105";
    }
}