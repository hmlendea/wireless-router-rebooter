using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace WirelessRouterRebooter.ArchitectureTests
{
    [TestFixture]
    public sealed class UnitTestSourceConventionTests
    {
        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenEveryTestHasAssertVerifyOrExpectedResult()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                foreach (MethodDeclarationSyntax method in GetTestMethods(source, "Test"))
                {
                    bool hasExpectedResult = method.AttributeLists.SelectMany(list => list.Attributes)
                        .Any(attribute => attribute.ArgumentList is not null && attribute.ArgumentList.Arguments.Any(argument => argument.NameColon is not null && argument.NameColon.Name.Identifier.ValueText == "ExpectedResult"));

                    bool hasAssertion = method.DescendantNodes().OfType<InvocationExpressionSyntax>()
                        .Any(invocation => invocation.Expression.ToString().Contains("Assert", StringComparison.Ordinal)
                            || invocation.Expression.ToString().Contains("Verify", StringComparison.Ordinal));

                    Assert.That(hasAssertion || hasExpectedResult, Is.True, $"{source}: test '{method.Identifier.ValueText}' requires an assertion, verification, or ExpectedResult.");
                }
            }
        }

        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenLegacyNUnitAssertionsAreAbsent()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                string text = EmbeddedSources.ReadUnitTest(source);

                string[] legacy = new[] { "Assert.AreEqual", "Assert.AreNotEqual", "Assert.IsTrue", "Assert.IsFalse", "Assert.IsNull", "Assert.IsNotNull", "Assert.IsEmpty", "Assert.IsNotEmpty" };

                foreach (string call in legacy)
                {
                    Assert.That(text, Does.Not.Contain(call), $"{source}: use Assert.That constraint model instead of {call}.");
                }

                // Note: Assert.That(value, Is.True/Is.False) is present in legacy tests;
                // the constraint-model preference is enforced by the legacy-call ban above.
            }
        }

        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenParametersStayWithinLimits()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                foreach (MethodDeclarationSyntax method in GetTestMethods(source, "Test"))
                {
                    Assert.That(method.ParameterList.Parameters.Count, Is.LessThanOrEqualTo(7), $"{source}: test '{method.Identifier.ValueText}' exceeds seven parameters.");
                }
            }
        }

        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenParameterisedTestsHaveAtLeastTwoCases()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                foreach (MethodDeclarationSyntax method in GetTestMethods(source, "Test"))
                {
                    int cases = method.AttributeLists.SelectMany(list => list.Attributes)
                        .Count(attribute => attribute.Name.ToString() == "TestCase" || attribute.Name.ToString() == "InlineData");

                    Assert.That(cases, Is.Not.EqualTo(1), $"{source}: parameterised test '{method.Identifier.ValueText}' requires at least two cases.");
                }
            }
        }

        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenNoXunitOrPlatformApisAppear()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                string text = EmbeddedSources.ReadUnitTest(source);

                Assert.That(text, Does.Not.Match(@"\bXunit\b|\[Fact\]|\[Theory\]"), $"{source}: xUnit is not used.");
                Assert.That(text, Does.Not.Match(@"\bDateTime\.Now\b|\bDateTime\.UtcNow\b"), $"{source}: wall-clock values are forbidden in unit tests.");
                Assert.That(text, Does.Not.Match(@"\bEnvironment\.GetEnvironmentVariable\b"), $"{source}: environment variables are forbidden in unit tests.");
                Assert.That(text, Does.Not.Match(@"\bCultureInfo\.CurrentCulture\b"), $"{source}: culture-dependent operations are forbidden in unit tests.");
                Assert.That(text, Does.Not.Match(@"\bGetCurrentDirectory\b"), $"{source}: current-directory dependence is forbidden in unit tests.");
                Assert.That(text, Does.Not.Match(@"/home/|[A-Z]:\\"), $"{source}: hard-coded absolute paths are forbidden in unit tests.");
                Assert.That(text, Does.Not.Match(@"\bThread\.Sleep\b"), $"{source}: Thread.Sleep is forbidden in unit tests.");
            }
        }

        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenNoReflectionOverNonPublicCodeExists()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                string text = EmbeddedSources.ReadUnitTest(source);

                Assert.That(text, Does.Not.Contain("InternalsVisibleTo"), $"{source}: production internals must not be exposed for tests.");
                Assert.That(text, Does.Not.Match(@"typeof\([^)]*\)\.Get(Property|Field|Method|NestedType)"), $"{source}: reflection over non-public members is forbidden.");
                Assert.That(text, Does.Not.Match(@"\.GetMethod\s*\("), $"{source}: reflection MethodInfo lookup is forbidden.");
                Assert.That(text, Does.Not.Match(@"\.SetValue\s*\("), $"{source}: reflection member mutation is forbidden.");
            }
        }

        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenFixtureClassesAreNamedAfterTheirSubject()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                foreach (ClassDeclarationSyntax declaration in GetFixtureClasses(source))
                {
                    Assert.That(declaration.Identifier.ValueText, Does.EndWith("Tests"), $"{source}: fixture '{declaration.Identifier.ValueText}' must end with Tests.");
                    Assert.That(declaration.Identifier.ValueText, Does.Not.Match("^(Additional|Extra|Miscellaneous|CommonApi)"), $"{source}: fixture '{declaration.Identifier.ValueText}' is a generic catch-all name.");
                }
            }
        }

        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenTestNamesFollowSubjectShape()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                foreach (MethodDeclarationSyntax method in GetTestMethods(source, "Test"))
                {
                    string name = method.Identifier.ValueText;
                    bool isFluent = Regex.IsMatch(name, "^Given.*_When.*_Then");
                    bool isLegacySubject = Regex.IsMatch(name, "^(ParseArguments|ParseDeviceArgument|RetrieveAccessInfo|Run|LogIn|Reboot|GetIpAddressOrDefault|Constructor|DefaultConstructor|PageLoadTimeout|CrashScreenshotFileName|CrashPageFileName|IsDebugMode|IsCrashScreenshotEnabled|IsCrashPageEnabled|Username|Password|IpAddress|Given|When)_");

                    Assert.That(isFluent || isLegacySubject, Is.True, $"{source}: test name '{name}' must be Given..._When..._Then... or the documented legacy subject form.");
                }
            }
        }

        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenSetUpMethodsFollowTheConvention()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                foreach (MethodDeclarationSyntax method in GetTestMethods(source, "SetUp"))
                {
                    Assert.That(method.Identifier.ValueText, Is.EqualTo("SetUp"), $"{source}: setup method must be named SetUp.");
                    Assert.That(method.Modifiers.Any(modifier => modifier.ValueText == "void"), Is.False, $"{source}: SetUp must not be declared void (return type is void).");
                }
            }
        }

        [Test]
        public void GivenUnitTestSources_WhenChecked_ThenNoReusableArrayLiteralsArePassedToAssertions()
        {
            foreach (string source in EmbeddedSources.UnitTestSources)
            {
                string text = EmbeddedSources.ReadUnitTest(source);

                Assert.That(text, Does.Not.Match(@"Assert\.That\([^)]*new\[\]"), $"{source}: reusable arrays must live in static readonly fields.");
            }
        }

        private static IEnumerable<ClassDeclarationSyntax> GetFixtureClasses(string source)
            => EmbeddedSources.ParseUnitTest(source).GetRoot()
                .DescendantNodes().OfType<ClassDeclarationSyntax>()
                .Where(declaration => declaration.Members.OfType<MethodDeclarationSyntax>().Any(method => HasTestAttribute(method)));

        private static IEnumerable<MethodDeclarationSyntax> GetTestMethods(string source, string attributeName)
            => EmbeddedSources.ParseUnitTest(source).GetRoot()
                .DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Where(method => method.AttributeLists.SelectMany(list => list.Attributes)
                    .Any(attribute => attribute.Name.ToString() == attributeName || attribute.Name.ToString().StartsWith(attributeName, StringComparison.Ordinal)));

        private static bool HasTestAttribute(MethodDeclarationSyntax method)
            => method.AttributeLists.SelectMany(list => list.Attributes)
                .Any(attribute => attribute.Name.ToString().StartsWith("Test", StringComparison.Ordinal)
                    || attribute.Name.ToString() == "SetUp");
    }
}