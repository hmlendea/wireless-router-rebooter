using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace WirelessRouterRebooter.ArchitectureTests
{
    [TestFixture]
    public sealed class LoggingConventionTests
    {
        private static string[] LoggerLevels => new[] { "Trace", "Debug", "Info", "Warn", "Warning", "Error", "Fatal" };

        [Test]
        public void GivenProductionSources_WhenChecked_ThenEveryLogCallStartsWithAnOperation()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (InvocationExpressionSyntax invocation in GetLogCalls(source))
                {
                    ArgumentSyntax first = invocation.ArgumentList.Arguments[0];
                    string expression = first.Expression.ToString();

                    Assert.That(
                        expression.StartsWith("Operation.", StringComparison.Ordinal) || expression.StartsWith("MyOperation.", StringComparison.Ordinal),
                        Is.True,
                        $"{source}: log calls must pass an Operation as the first argument.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenErrorAndFatalCallsPassTheException()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (InvocationExpressionSyntax invocation in GetLogCalls(source))
                {
                    if (invocation.Expression is not MemberAccessExpressionSyntax accessor)
                    {
                        continue;
                    }

                    string level = accessor.Name.Identifier.ValueText;

                    if (level != "Error" && level != "Fatal")
                    {
                        continue;
                    }

                    bool passesException = invocation.ArgumentList.Arguments
                        .Any(argument => argument.Expression is IdentifierNameSyntax identifier && (identifier.Identifier.ValueText == "ex" || identifier.Identifier.ValueText.Contains("xception", StringComparison.Ordinal)));

                    Assert.That(passesException, Is.True, $"{source}: {level} calls must pass the exception through the dedicated argument.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenSecretsAreNeverPassedAsLogValues()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (InvocationExpressionSyntax invocation in GetLogCalls(source))
                {
                    foreach (ArgumentSyntax argument in invocation.ArgumentList.Arguments)
                    {
                        string text = argument.Expression.ToString();

                        Assert.That(text.Contains("Password", StringComparison.Ordinal), Is.False, $"{source}: passwords must not be logged.");
                        Assert.That(text.Contains("Secret", StringComparison.Ordinal), Is.False, $"{source}: secrets must not be logged.");
                        Assert.That(text.Contains("Token", StringComparison.Ordinal), Is.False, $"{source}: tokens must not be logged.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenExceptionTextIsNotEmbeddedInMessages()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (InvocationExpressionSyntax invocation in GetLogCalls(source))
                {
                    foreach (ArgumentSyntax argument in invocation.ArgumentList.Arguments)
                    {
                        string text = argument.Expression.ToString();

                        Assert.That(text.Contains(".Message", StringComparison.Ordinal), Is.False, $"{source}: exception messages must not be embedded as text.");
                        Assert.That(text.Contains("StackTrace", StringComparison.Ordinal), Is.False, $"{source}: stack traces must not be embedded as text.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenCustomLoggingTypesResideInLoggingNamespace()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();
                string namespaceName = SourceAnalysis.GetNamespace(EmbeddedSources.ParseProduction(source));

                foreach (ClassDeclarationSyntax declaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
                {
                    if (declaration.BaseList is null)
                    {
                        continue;
                    }

                    bool extendsLoggingBase = declaration.BaseList.Types
                        .Any(baseType => baseType.Type.ToString().Contains("LogInfoKey", StringComparison.Ordinal) || baseType.Type.ToString().Contains("Operation", StringComparison.Ordinal));

                    if (!extendsLoggingBase)
                    {
                        continue;
                    }

                    Assert.That(namespaceName.EndsWith(".Logging", StringComparison.Ordinal), Is.True, $"{source}: custom logging types belong in the .Logging namespace.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenLogKeysUseStructuredEntries()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (ObjectCreationExpressionSyntax creation in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<ObjectCreationExpressionSyntax>()
                    .Where(creation => creation.Type.ToString() == "LogInfo"))
                {
                    Assert.That(creation.ArgumentList, Is.Not.Null, $"{source}: LogInfo entries require a key and a value.");
                    Assert.That(creation.ArgumentList!.Arguments.Count, Is.EqualTo(2), $"{source}: LogInfo entries require a key and a value.");
                }
            }
        }

        private static IEnumerable<InvocationExpressionSyntax> GetLogCalls(string source)
            => EmbeddedSources.ParseProduction(source).GetRoot()
                .DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression is MemberAccessExpressionSyntax accessor
                    && LoggerLevels.Contains(accessor.Name.Identifier.ValueText));
    }
}