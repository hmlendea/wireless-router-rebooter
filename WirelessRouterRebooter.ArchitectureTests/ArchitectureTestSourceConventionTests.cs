using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace WirelessRouterRebooter.ArchitectureTests
{
    [TestFixture]
    public sealed class ArchitectureTestSourceConventionTests
    {
        [Test]
        public void GivenArchitectureTestSources_WhenChecked_ThenEveryFileHasOneMatchingType()
        {
            foreach (string source in EmbeddedSources.ArchitectureTestSources)
            {
                SyntaxNode root = EmbeddedSources.ParseArchitectureTest(source).GetRoot();

                string[] declaredTypes = root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>()
                    .Select(declaration => declaration.Identifier.ValueText)
                    .Concat(root.DescendantNodes().OfType<DelegateDeclarationSyntax>().Select(declaration => declaration.Identifier.ValueText))
                    .ToArray();

                Assert.That(declaredTypes, Has.Length.EqualTo(1), $"{source}: exactly one type is required.");
                Assert.That(declaredTypes[0], Is.EqualTo(EmbeddedSources.GetStem(source)), $"{source}: type and file names must match.");
            }
        }

        [Test]
        public void GivenArchitectureTestSources_WhenChecked_ThenFixturesUseTestSuffixAndFixtureAttribute()
        {
            foreach (string source in EmbeddedSources.ArchitectureTestSources)
            {
                foreach (ClassDeclarationSyntax declaration in EmbeddedSources.ParseArchitectureTest(source).GetRoot()
                    .DescendantNodes().OfType<ClassDeclarationSyntax>()
                    .Where(declaration => declaration.Members.OfType<MethodDeclarationSyntax>().Any(method => HasTestAttribute(method))))
                {
                    Assert.That(declaration.Identifier.ValueText, Does.EndWith("Tests"), $"{source}: fixture '{declaration.Identifier.ValueText}' must end with Tests.");
                    Assert.That(declaration.AttributeLists.SelectMany(list => list.Attributes).Any(attribute => attribute.Name.ToString() == "TestFixture"), Is.True, $"{source}: fixture '{declaration.Identifier.ValueText}' requires TestFixture.");
                }
            }
        }

        [Test]
        public void GivenArchitectureTestSources_WhenChecked_ThenTestMethodsUseFluentNaming()
        {
            foreach (string source in EmbeddedSources.ArchitectureTestSources)
            {
                foreach (MethodDeclarationSyntax method in EmbeddedSources.ParseArchitectureTest(source).GetRoot()
                    .DescendantNodes().OfType<MethodDeclarationSyntax>()
                    .Where(method => HasTestAttribute(method)))
                {
                    Assert.That(method.Identifier.ValueText, Does.Match("^Given.*_When.*_Then"), $"{source}: test '{method.Identifier.ValueText}' must be Given..._When..._Then.");
                }
            }
        }

        [Test]
        public void GivenArchitectureTestSources_WhenChecked_ThenNamespacesMatchFolders()
        {
            foreach (string source in EmbeddedSources.ArchitectureTestSources)
            {
                string expected = GetExpectedNamespace(source);
                string[] namespaces = EmbeddedSources.ParseArchitectureTest(source).GetRoot()
                    .DescendantNodes().OfType<NamespaceDeclarationSyntax>()
                    .Select(declaration => declaration.Name.ToString())
                    .ToArray();

                Assert.That(namespaces, Has.Length.EqualTo(1), $"{source}: one block namespace is required.");
                Assert.That(namespaces[0], Is.EqualTo(expected), $"{source}: namespace must mirror its folder.");
            }
        }

        [Test]
        public void GivenArchitectureTestSources_WhenChecked_ThenProductionConventionsAreSatisfied()
        {
            foreach (string source in EmbeddedSources.ArchitectureTestSources)
            {
                string text = EmbeddedSources.ReadArchitectureTest(source);
                SyntaxNode root = EmbeddedSources.ParseArchitectureTest(source).GetRoot();

                Assert.That(root.DescendantNodes().OfType<VariableDeclarationSyntax>().Any(declaration => declaration.Type.IsVar), Is.False, $"{source}: implicit typing is forbidden.");
                Assert.That(text, Does.Not.Match(@"\b(?:==|!=)\s*null\b"), $"{source}: use is null patterns.");
                Assert.That(text, Does.Not.Match(@"\bSystem\.(String|Int32|Int64|Boolean|Object|Byte|Char|Double|Single|Decimal|DateTime|Exception|Guid|Convert|Console|Environment|Math)\b"), $"{source}: use imports instead of inline BCL names.");
            }
        }

        [Test]
        public void GivenArchitectureTestSources_WhenChecked_ThenParameterLimitsAreSatisfied()
        {
            foreach (string source in EmbeddedSources.ArchitectureTestSources)
            {
                foreach (MethodDeclarationSyntax method in EmbeddedSources.ParseArchitectureTest(source).GetRoot()
                    .DescendantNodes().OfType<MethodDeclarationSyntax>())
                {
                    Assert.That(method.ParameterList.Parameters.Count, Is.LessThanOrEqualTo(7), $"{source}: method '{method.Identifier.ValueText}' exceeds seven parameters.");
                }
            }
        }

        private static bool HasTestAttribute(MethodDeclarationSyntax method)
            => method.AttributeLists.SelectMany(list => list.Attributes)
                .Any(attribute => attribute.Name.ToString() == "Test" || attribute.Name.ToString() == "TestCase");

        private static string GetExpectedNamespace(string source)
        {
            int separator = source.LastIndexOf('/');

            if (separator < 0)
            {
                return "WirelessRouterRebooter.ArchitectureTests";
            }

            return $"WirelessRouterRebooter.ArchitectureTests.{source.Substring(0, separator).Replace('/', '.')}";
        }
    }
}