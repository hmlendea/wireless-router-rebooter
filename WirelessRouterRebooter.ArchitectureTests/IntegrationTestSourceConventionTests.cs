using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace WirelessRouterRebooter.ArchitectureTests
{
    [TestFixture]
    public sealed class IntegrationTestSourceConventionTests
    {
        [Test]
        public void GivenIntegrationTestSources_WhenChecked_ThenFixturesAreNamedAfterTheirSubject()
        {
            foreach (string source in EmbeddedSources.IntegrationTestSources)
            {
                foreach (ClassDeclarationSyntax declaration in EmbeddedSources.ParseIntegrationTest(source).GetRoot()
                    .DescendantNodes().OfType<ClassDeclarationSyntax>()
                    .Where(declaration => declaration.AttributeLists.SelectMany(list => list.Attributes)
                        .Any(attribute => attribute.Name.ToString() == "TestFixture")))
                {
                    Assert.That(declaration.Identifier.ValueText, Does.EndWith("Tests"), $"{source}: integration fixture must end with Tests.");
                    Assert.That(declaration.Identifier.ValueText, Does.Not.Match("^(Additional|Extra|Miscellaneous|CommonApi)"), $"{source}: generic catch-all fixture names are forbidden.");
                }
            }
        }

        [Test]
        public void GivenIntegrationTestSources_WhenChecked_ThenTestNamesUseFluentShape()
        {
            foreach (string source in EmbeddedSources.IntegrationTestSources)
            {
                foreach (MethodDeclarationSyntax method in GetTestMethods(source))
                {
                    Assert.That(method.Identifier.ValueText, Does.Match("^Given.*_When.*_Then"), $"{source}: integration test '{method.Identifier.ValueText}' must be Given..._When..._Then.");
                }
            }
        }

        [Test]
        public void GivenIntegrationTestSources_WhenChecked_ThenEveryTestAssertsOrVerifies()
        {
            foreach (string source in EmbeddedSources.IntegrationTestSources)
            {
                foreach (MethodDeclarationSyntax method in GetTestMethods(source))
                {
                    bool hasAssertion = method.DescendantNodes().OfType<InvocationExpressionSyntax>()
                        .Any(invocation => invocation.Expression.ToString().Contains("Assert", StringComparison.Ordinal)
                            || invocation.Expression.ToString().Contains("Verify", StringComparison.Ordinal));

                    Assert.That(hasAssertion, Is.True, $"{source}: integration test '{method.Identifier.ValueText}' requires an assertion or verification.");
                }
            }
        }

        [Test]
        public void GivenIntegrationTestSources_WhenChecked_ThenParameterisationAndMocksAreDeterministic()
        {
            foreach (string source in EmbeddedSources.IntegrationTestSources)
            {
                string text = EmbeddedSources.ReadIntegrationTest(source);

                Assert.That(text, Does.Not.Match(@"\bXunit\b|\[Fact\]|\[Theory\]"), $"{source}: xUnit is not used.");
                Assert.That(text, Does.Not.Match(@"\bDateTime\.Now\b|\bDateTime\.UtcNow\b"), $"{source}: wall-clock values are forbidden.");
                Assert.That(text, Does.Not.Match(@"\bEnvironment\.GetEnvironmentVariable\b"), $"{source}: environment variables are forbidden.");
                Assert.That(text, Does.Not.Match(@"/home/|[A-Z]:\\"), $"{source}: hard-coded absolute paths are forbidden.");
                Assert.That(text, Does.Not.Match(@"\bThread\.Sleep\b"), $"{source}: Thread.Sleep is forbidden.");
                Assert.That(text, Does.Not.Match(@"\bHttpClient\b"), $"{source}: external network calls are forbidden; use mocks.");

                foreach (MethodDeclarationSyntax method in GetTestMethods(source))
                {
                    int cases = method.AttributeLists.SelectMany(list => list.Attributes)
                        .Count(attribute => attribute.Name.ToString() == "TestCase");

                    Assert.That(cases, Is.Not.EqualTo(1), $"{source}: parameterised test '{method.Identifier.ValueText}' requires at least two cases.");
                    Assert.That(method.ParameterList.Parameters.Count, Is.LessThanOrEqualTo(7), $"{source}: test '{method.Identifier.ValueText}' exceeds seven parameters.");
                }
            }
        }

        [Test]
        public void GivenIntegrationTestSources_WhenChecked_ThenNamespacesMatchFolders()
        {
            foreach (string source in EmbeddedSources.IntegrationTestSources)
            {
                string expected = GetExpectedNamespace(source);
                string[] namespaces = EmbeddedSources.ParseIntegrationTest(source).GetRoot()
                    .DescendantNodes().OfType<NamespaceDeclarationSyntax>()
                    .Select(declaration => declaration.Name.ToString())
                    .ToArray();

                Assert.That(namespaces, Has.Length.EqualTo(1), $"{source}: one block namespace is required.");
                Assert.That(namespaces[0], Is.EqualTo(expected), $"{source}: namespace must mirror its folder.");
            }
        }

        private static IEnumerable<MethodDeclarationSyntax> GetTestMethods(string source)
            => EmbeddedSources.ParseIntegrationTest(source).GetRoot()
                .DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Where(method => method.AttributeLists.SelectMany(list => list.Attributes)
                    .Any(attribute => attribute.Name.ToString() == "Test" || attribute.Name.ToString() == "TestCase"));

        private static string GetExpectedNamespace(string source)
        {
            int separator = source.LastIndexOf('/');

            if (separator < 0)
            {
                return "WirelessRouterRebooter.IntegrationTests";
            }

            return $"WirelessRouterRebooter.IntegrationTests.{source.Substring(0, separator).Replace('/', '.')}";
        }
    }
}