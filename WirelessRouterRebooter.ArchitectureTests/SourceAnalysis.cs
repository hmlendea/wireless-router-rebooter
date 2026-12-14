using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace WirelessRouterRebooter.ArchitectureTests
{
    internal static class SourceAnalysis
    {
        internal static IReadOnlyList<SyntaxTree> ParseProductionTrees()
            => EmbeddedSources.ProductionSources
                .Select(EmbeddedSources.ParseProduction)
                .ToArray();

        internal static IReadOnlyList<SyntaxTree> ParseUnitTestTrees()
            => EmbeddedSources.UnitTestSources
                .Select(EmbeddedSources.ParseUnitTest)
                .ToArray();

        internal static IReadOnlyList<SyntaxTree> ParseIntegrationTestTrees()
            => EmbeddedSources.IntegrationTestSources
                .Select(EmbeddedSources.ParseIntegrationTest)
                .ToArray();

        internal static IReadOnlyList<SyntaxTree> ParseArchitectureTestTrees()
            => EmbeddedSources.ArchitectureTestSources
                .Select(EmbeddedSources.ParseArchitectureTest)
                .ToArray();

        internal static SyntaxNode Root(SyntaxTree tree)
            => tree.GetRoot();

        internal static IEnumerable<SyntaxNode> Descendants(SyntaxTree tree, Type nodeType)
            => tree.GetRoot().DescendantNodes().Where(node => nodeType.IsInstanceOfType(node));

        internal static IEnumerable<TNode> DescendantNodes<TNode>(SyntaxTree tree)
            where TNode : SyntaxNode
            => tree.GetRoot().DescendantNodes().OfType<TNode>();

        internal static bool HasModifier(SyntaxNode node, string modifier)
            => node switch
            {
                BaseTypeDeclarationSyntax declaration => declaration.Modifiers.Any(token => token.ValueText == modifier),
                BaseMethodDeclarationSyntax method => method.Modifiers.Any(token => token.ValueText == modifier),
                BasePropertyDeclarationSyntax property => property.Modifiers.Any(token => token.ValueText == modifier),
                FieldDeclarationSyntax field => field.Modifiers.Any(token => token.ValueText == modifier),
                _ => false
            };

        internal static bool HasModifierOfKind(SyntaxNode node, SyntaxKind kind)
            => node switch
            {
                BaseTypeDeclarationSyntax declaration => declaration.Modifiers.Any(token => token.IsKind(kind)),
                BaseMethodDeclarationSyntax method => method.Modifiers.Any(token => token.IsKind(kind)),
                BasePropertyDeclarationSyntax property => property.Modifiers.Any(token => token.IsKind(kind)),
                FieldDeclarationSyntax field => field.Modifiers.Any(token => token.IsKind(kind)),
                _ => false
            };

        internal static bool IsPublicOrProtected(SyntaxNode node)
            => HasModifier(node, "public") || HasModifier(node, "protected");

        internal static string GetNamespace(SyntaxTree tree)
            => DescendantNodes<NamespaceDeclarationSyntax>(tree).FirstOrDefault()?.Name.ToString() ?? string.Empty;

        internal static string GetDeclaredTypeName(SyntaxTree tree)
            => DescendantNodes<BaseTypeDeclarationSyntax>(tree).FirstOrDefault()?.Identifier.ValueText
                ?? DescendantNodes<DelegateDeclarationSyntax>(tree).FirstOrDefault()?.Identifier.ValueText
                ?? string.Empty;

        internal static string GetStem(string source)
            => EmbeddedSources.GetStem(source);

        internal static IEnumerable<MethodDeclarationSyntax> GetTestMethods(SyntaxTree tree, string attributeName)
            => DescendantNodes<MethodDeclarationSyntax>(tree)
                .Where(method => HasAttribute(method, attributeName));

        internal static bool HasAttribute(SyntaxNode node, string attributeName)
            => node switch
            {
                MethodDeclarationSyntax method => method.AttributeLists
                    .SelectMany(list => list.Attributes)
                    .Any(attribute => attribute.Name.ToString() == attributeName),
                ClassDeclarationSyntax declaration => declaration.AttributeLists
                    .SelectMany(list => list.Attributes)
                    .Any(attribute => attribute.Name.ToString() == attributeName),
                _ => false
            };

        internal static int GetCountOfAttribute(SyntaxNode node, string attributeName)
            => node switch
            {
                MethodDeclarationSyntax method => method.AttributeLists
                    .SelectMany(list => list.Attributes)
                    .Count(attribute => attribute.Name.ToString() == attributeName),
                _ => 0
            };

        internal static void AssertSourceConvention(bool condition, string source, string message)
            => Assert.That(condition, Is.True, $"{source}: {message}");

        internal static void AssertNoViolations(IEnumerable<string> violations, string ruleName)
        {
            string[] found = violations.ToArray();

            Assert.That(found, Is.Empty, $"{ruleName}: {string.Join("; ", found)}");
        }
    }
}