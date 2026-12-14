using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace WirelessRouterRebooter.ArchitectureTests
{
    [TestFixture]
    public sealed class LayoutConventionTests
    {
        [Test]
        public void GivenProductionSources_WhenChecked_ThenIndentationIsMultipleOfFour()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (string line in EmbeddedSources.ReadProduction(source).Split('\n').Where(line => line.Trim().Length > 0))
                {
                    int indent = 0;

                    while (indent < line.Length && line[indent] == ' ')
                    {
                        indent++;
                    }

                    Assert.That(indent % 4, Is.EqualTo(0), $"{source}: indentation must be a multiple of four spaces.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNoLineEndsWithArrow()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                Assert.That(EmbeddedSources.ReadProduction(source), Does.Not.Match(@"=>\s*\n"), $"{source}: a line must not end with =>.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenConditionalHeadersAreWithinSeventyTwo()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (string line in EmbeddedSources.ReadProduction(source).Split('\n'))
                {
                    if (Regex.IsMatch(line, @"^\s*if\s*\("))
                    {
                        Assert.That(line.TrimEnd().Length, Is.LessThanOrEqualTo(72), $"{source}: conditional header exceeds 72 characters.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenElseIfIsOnOneLine()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (ElseClauseSyntax clause in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<ElseClauseSyntax>())
                {
                    Assert.That(clause.Statement is IfStatementSyntax, Is.False, $"{source}: else if must be on one line.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenControlFlowStatementsAreSeparatedByBlankLines()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();
                string[] lines = EmbeddedSources.ReadProduction(source).Split('\n');

                foreach (BlockSyntax block in root.DescendantNodes().OfType<BlockSyntax>())
                {
                    for (int index = 1; index < block.Statements.Count; index++)
                    {
                        StatementSyntax previous = block.Statements[index - 1];
                        StatementSyntax current = block.Statements[index];

                        if (!IsControlFlowOrReturn(current) || IsControlFlow(previous))
                        {
                            continue;
                        }

                        int previousEnd = previous.GetLocation().GetLineSpan().EndLinePosition.Line;
                        int currentStart = current.GetLocation().GetLineSpan().StartLinePosition.Line;
                        int blanks = 0;

                        for (int lineIndex = previousEnd + 1; lineIndex < currentStart; lineIndex++)
                        {
                            if (lines[lineIndex].Trim().Length == 0)
                            {
                                blanks++;
                            }
                        }

                        Assert.That(blanks, Is.GreaterThanOrEqualTo(1), $"{source}:{currentStart + 1}: a blank line is required before control flow.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenMethodsAreSeparatedByExactlyOneBlankLine()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();
                string[] lines = EmbeddedSources.ReadProduction(source).Split('\n');

                foreach (TypeDeclarationSyntax type in root.DescendantNodes().OfType<TypeDeclarationSyntax>())
                {
                    MethodDeclarationSyntax[] methods = type.Members.OfType<MethodDeclarationSyntax>().ToArray();

                    for (int index = 1; index < methods.Length; index++)
                    {
                        MethodDeclarationSyntax previous = methods[index - 1];
                        MethodDeclarationSyntax current = methods[index];
                        int previousEnd = previous.GetLocation().GetLineSpan().EndLinePosition.Line;
                        int currentStart = current.GetLocation().GetLineSpan().StartLinePosition.Line;
                        int gap = currentStart - previousEnd - 1;
                        int blanks = 0;

                        for (int lineIndex = previousEnd + 1; lineIndex < currentStart; lineIndex++)
                        {
                            if (lines[lineIndex].Trim().Length == 0)
                            {
                                blanks++;
                            }
                        }

                        Assert.That(gap, Is.EqualTo(1), $"{source}: method '{current.Identifier.ValueText}' must follow exactly one blank line.");
                        Assert.That(blanks, Is.EqualTo(1), $"{source}: method '{current.Identifier.ValueText}' must follow exactly one blank line.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNoBlankLinePrecedesElseCatchOrFinally()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string[] lines = EmbeddedSources.ReadProduction(source).Split('\n');

                for (int index = 1; index < lines.Length; index++)
                {
                    string trimmed = lines[index].TrimStart();
                    bool isClause = trimmed.StartsWith("else", StringComparison.Ordinal) || trimmed.StartsWith("catch", StringComparison.Ordinal) || trimmed.StartsWith("finally", StringComparison.Ordinal);

                    if (isClause)
                    {
                        Assert.That(lines[index - 1].Trim().Length, Is.Not.EqualTo(0), $"{source}:{index + 1}: no blank line before else/catch/finally.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNoBlankLineAtBlockBoundaries()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string[] lines = EmbeddedSources.ReadProduction(source).Split('\n');

                for (int index = 0; index < lines.Length; index++)
                {
                    string trimmed = lines[index].Trim();

                    if (trimmed.EndsWith('{') && index + 1 < lines.Length)
                    {
                        Assert.That(lines[index + 1].Trim().Length, Is.Not.EqualTo(0), $"{source}:{index + 1}: no blank line after {{.");
                    }

                    if (trimmed.Length == 0 && index + 1 < lines.Length && lines[index + 1].TrimStart().StartsWith('}'))
                    {
                        Assert.Fail($"{source}:{index + 1}: no blank line before }}.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenPropertiesAreSeparatedByExactlyOneBlankLine()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string[] lines = EmbeddedSources.ReadProduction(source).Split('\n');
                int previousProperty = -10;

                for (int index = 0; index < lines.Length; index++)
                {
                    if (Regex.IsMatch(lines[index], @"^\s*(public|private|internal|protected)\b.*\{\s*get;"))
                    {
                        if (previousProperty >= 0)
                        {
                            Assert.That(index - previousProperty, Is.EqualTo(2), $"{source}:{index + 1}: properties must be separated by exactly one blank line.");
                        }

                        previousProperty = index;
                    }
                    else if (lines[index].Trim().Length > 0)
                    {
                        previousProperty = -10;
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenUsingsAreGroupedAndAlphabetised()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string[] usings = EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<UsingDirectiveSyntax>()
                    .Select(directive => directive.Name?.ToString() ?? string.Empty)
                    .ToArray();

                if (usings.Length == 0)
                {
                    continue;
                }

                int lastCategory = -1;
                int lastSeenCategory = -1;
                string? lastInGroup = null;

                foreach (string name in usings)
                {
                    int category = GetUsingCategory(name);
                    Assert.That(category, Is.GreaterThanOrEqualTo(lastCategory), $"{source}: using '{name}' is out of group order.");

                    if (category != lastSeenCategory)
                    {
                        lastInGroup = null;
                        lastSeenCategory = category;
                    }

                    if (lastInGroup is not null)
                    {
                        Assert.That(string.CompareOrdinal(name, lastInGroup), Is.GreaterThanOrEqualTo(0), $"{source}: using '{name}' is not alphabetised.");
                    }

                    lastInGroup = name;
                    lastCategory = Math.Max(lastCategory, category);
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenExactlyOneBlankLinePrecedesNamespace()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string[] lines = EmbeddedSources.ReadProduction(source).Split('\n');
                int lastUsing = -1;
                int namespaceLine = -1;

                for (int index = 0; index < lines.Length; index++)
                {
                    string trimmed = lines[index].Trim();

                    if (trimmed.StartsWith("using ", StringComparison.Ordinal) && trimmed.EndsWith(';'))
                    {
                        lastUsing = index;
                    }

                    if (trimmed.StartsWith("namespace ", StringComparison.Ordinal))
                    {
                        namespaceLine = index;
                        break;
                    }
                }

                if (lastUsing < 0 || namespaceLine < 0)
                {
                    continue;
                }

                Assert.That(namespaceLine - lastUsing - 1, Is.EqualTo(1), $"{source}: exactly one blank line before namespace.");
            }
        }

        private static bool IsControlFlow(StatementSyntax statement)
            => statement is IfStatementSyntax
                || statement is ForStatementSyntax
                || statement is ForEachStatementSyntax
                || statement is WhileStatementSyntax
                || statement is DoStatementSyntax
                || statement is SwitchStatementSyntax
                || statement is TryStatementSyntax
                || statement is UsingStatementSyntax;

        private static bool IsControlFlowOrReturn(StatementSyntax statement)
            => IsControlFlow(statement) || statement is ReturnStatementSyntax || statement is ThrowStatementSyntax;

        private static int GetUsingCategory(string name)
        {
            if (name.StartsWith("System", StringComparison.Ordinal))
            {
                return 0;
            }

            if (name.StartsWith("Microsoft", StringComparison.Ordinal))
            {
                return 1;
            }

            if (name.StartsWith("WirelessRouterRebooter", StringComparison.Ordinal))
            {
                return 3;
            }

            return 2;
        }
    }
}