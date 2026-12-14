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
    public sealed class SyntaxConventionTests
    {
        [Test]
        public void GivenProductionSources_WhenChecked_ThenEqualsNullAndNullForgivingAreAbsent()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string text = EmbeddedSources.ReadProduction(source);
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();

                Assert.That(text, Does.Not.Match(@"\b(?:==|!=)\s*null\b"), $"{source}: use is null patterns.");
                Assert.That(text, Does.Not.Match(@"\bnull\s*(?:==|!=)"), $"{source}: use is null patterns.");
                Assert.That(root.DescendantNodes().OfType<BinaryExpressionSyntax>().Any(expression => expression.IsKind(SyntaxKind.CoalesceExpression)), Is.False, $"{source}: ?? is forbidden.");
                Assert.That(text, Does.Not.Match(@"\w!(?=\s*[;.,)\]])"), $"{source}: null-forgiving operator is forbidden.");
                Assert.That(text, Does.Not.Match(@"\bnull!"), $"{source}: null-forgiving operator is forbidden.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenForbiddenTypesAndConstructorsAreAbsent()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();

                Assert.That(root.DescendantNodes().OfType<RecordDeclarationSyntax>(), Is.Empty, $"{source}: records are forbidden.");
                Assert.That(root.DescendantNodes().OfType<TupleTypeSyntax>(), Is.Empty, $"{source}: tuple types are forbidden.");
                Assert.That(root.DescendantNodes().OfType<TupleExpressionSyntax>(), Is.Empty, $"{source}: tuple expressions are forbidden.");
                Assert.That(root.DescendantNodes().OfType<AccessorDeclarationSyntax>().Any(accessor => accessor.IsKind(SyntaxKind.InitAccessorDeclaration)), Is.False, $"{source}: init accessors are forbidden.");
                Assert.That(root.DescendantNodes().OfType<UsingStatementSyntax>(), Is.Empty, $"{source}: using statements are forbidden.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenForbiddenStatementsAndKeywordsAreAbsent()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string text = EmbeddedSources.ReadProduction(source);
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();

                string[] forbidden = new[] { "pragma", "unsafe", "dynamic", "goto", "fixed", "stackalloc", "checked" };
                foreach (string token in forbidden)
                {
                    Assert.That(text, Does.Not.Match(@"\b" + token + @"\b"), $"{source}: {token} is forbidden.");
                }

                Assert.That(root.DescendantNodes().OfType<LockStatementSyntax>(), Is.Empty, $"{source}: lock statements are forbidden.");
                Assert.That(root.DescendantNodes().OfType<UnsafeStatementSyntax>(), Is.Empty, $"{source}: unsafe statements are forbidden.");
                Assert.That(text, Does.Not.Match(@"\bThread\.Sleep\b"), $"{source}: Thread.Sleep is forbidden.");
                Assert.That(text, Does.Not.Match(@"\bTask\.Delay\b"), $"{source}: Task.Delay is forbidden.");
                Assert.That(text, Does.Not.Match(@"\bConsole\.Buffer"), $"{source}: console buffer geometry must not be assumed.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenRethrowsAreBare()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                CatchClauseSyntax[] catches = EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<CatchClauseSyntax>().ToArray();

                foreach (CatchClauseSyntax clause in catches)
                {

                    if (clause.Declaration is null || clause.Declaration.Identifier.ValueText.Length == 0)
                    {
                        continue;
                    }

                    string identifier = clause.Declaration.Identifier.ValueText;
                    IEnumerable<ThrowStatementSyntax> rethrows = clause.Block.DescendantNodes().OfType<ThrowStatementSyntax>()
                        .Where(statement => statement.Expression is IdentifierNameSyntax name && name.Identifier.ValueText == identifier);

                    Assert.That(rethrows, Is.Empty, $"{source}: bare throw; must be used.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenCatchBlocksAreNotEmpty()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                IEnumerable<CatchClauseSyntax> emptyCatches = EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<CatchClauseSyntax>()
                    .Where(clause => clause.Block.Statements.Count == 0);

                Assert.That(emptyCatches, Is.Empty, $"{source}: catch blocks must not be empty.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNoAsyncOrCancellationFormsExist()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();

                Assert.That(root.DescendantNodes().OfType<MethodDeclarationSyntax>().Any(method => method.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.AsyncKeyword)) && method.ReturnType.ToString() == "void"), Is.False, $"{source}: async void is forbidden.");
                Assert.That(root.DescendantNodes().OfType<AwaitExpressionSyntax>(), Is.Empty, $"{source}: async/await is not used in this application.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenParametersAreValid()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();
                IEnumerable<ParameterSyntax> parameters = root.DescendantNodes().OfType<ParameterSyntax>();

                Assert.That(parameters.Any(parameter => parameter.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.RefKeyword))), Is.False, $"{source}: ref parameters are forbidden.");
                Assert.That(parameters.Any(parameter => parameter.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.OutKeyword))), Is.False, $"{source}: out parameters are forbidden.");
                Assert.That(parameters.Any(parameter => parameter.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.InKeyword))), Is.False, $"{source}: in parameters are forbidden.");
                Assert.That(parameters.Any(parameter => parameter.Default is not null), Is.False, $"{source}: optional parameters are forbidden.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNoCollectionLiteralsAreMaterialisedAsConcreteInPublicContracts()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (MemberDeclarationSyntax member in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<MemberDeclarationSyntax>()
                    .Where(member => member.Modifiers.Any(modifier => modifier.ValueText == "public" || modifier.ValueText == "protected")))
                {
                    string signature = member.ToString();
                    Assert.That(signature, Does.Not.Match(@"\b(?:List|IList|IReadOnlyList|HashSet|ICollection|IReadOnlyCollection|IReadOnlyDictionary|Dictionary)<"), $"{source}: public contracts use IEnumerable<T>.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNoFreshCollectionInitialisersUseNewKeyword()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string text = EmbeddedSources.ReadProduction(source);
                Assert.That(text, Does.Not.Match(@"\bnew\s+(?:List|Dictionary|HashSet|SortedDictionary|LinkedList)<"), $"{source}: use collection expressions.");
                Assert.That(text, Does.Not.Match(@"\bnew\s+[A-Za-z_][A-Za-z0-9_]*\[\s*\]"), $"{source}: use collection expressions or initialisers.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenBooleanOperatorsAreNotMixed()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (BinaryExpressionSyntax expression in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<BinaryExpressionSyntax>()
                    .Where(expression => expression.IsKind(SyntaxKind.LogicalAndExpression) || expression.IsKind(SyntaxKind.LogicalOrExpression)))
                {
                    bool hasAnd = expression.DescendantNodesAndSelf().OfType<BinaryExpressionSyntax>().Any(node => node.IsKind(SyntaxKind.LogicalAndExpression));
                    bool hasOr = expression.DescendantNodesAndSelf().OfType<BinaryExpressionSyntax>().Any(node => node.IsKind(SyntaxKind.LogicalOrExpression));
                    Assert.That(hasAnd && hasOr, Is.False, $"{source}: && and || must not be mixed in one expression.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenExpressionBodiesAreUsedForSingleExpressionMethods()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                MethodDeclarationSyntax[] methods = EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<MethodDeclarationSyntax>().ToArray();

                foreach (MethodDeclarationSyntax method in methods.Where(method => method.Body is not null && method.Body.Statements.Count == 1))
                {
                    StatementSyntax statement = method.Body!.Statements[0];
                    bool isSingleExpression = false;
                    if (statement is ReturnStatementSyntax returnStatement && returnStatement.Expression is not null)
                    {
                        isSingleExpression = true;
                    }

                    if (statement is ExpressionStatementSyntax expressionStatement && expressionStatement.Expression is InvocationExpressionSyntax)
                    {
                        isSingleExpression = true;
                    }

                    Assert.That(isSingleExpression, Is.False, $"{source}: method '{method.Identifier.ValueText}' must use an expression body.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenComputedPropertiesUseExpressionBodies()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (PropertyDeclarationSyntax property in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<PropertyDeclarationSyntax>()
                    .Where(property => property.AccessorList is not null && property.AccessorList.Accessors.Count == 1))
                {
                    AccessorDeclarationSyntax accessor = property.AccessorList!.Accessors[0];

                    if (IsGetAccessor(accessor) && accessor.Body is not null && accessor.Body.Statements.Count == 1 && accessor.Body.Statements[0] is ReturnStatementSyntax)
                    {
                        Assert.Fail($"{source}: computed property '{property.Identifier.ValueText}' must use =>.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenManualIncrementsAreAbsent()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string text = EmbeddedSources.ReadProduction(source);
                string[] lines = text.Split('\n');
                foreach (string line in lines)
                {
                    Match match = Regex.Match(line, @"\b([A-Za-z_][A-Za-z0-9_]*)\s*=\s*\1\s*[\+\-]\s*1\b");
                    Assert.That(match.Success, Is.False, $"{source}: use += 1 / -= 1.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNoDuplicateUsingsExist()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string[] usings = EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<UsingDirectiveSyntax>()
                    .Select(directive => directive.Name?.ToString() ?? string.Empty)
                    .ToArray();

                Assert.That(usings.Distinct(StringComparer.Ordinal).Count(), Is.EqualTo(usings.Length), $"{source}: duplicate usings are forbidden.");
            }
        }

        private static bool IsGetAccessor(AccessorDeclarationSyntax accessor)
            => accessor.Keyword.ValueText == "get";
    }
}