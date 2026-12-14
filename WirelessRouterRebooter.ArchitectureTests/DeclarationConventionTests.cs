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
    public sealed class DeclarationConventionTests
    {
        [Test]
        public void GivenProductionSources_WhenChecked_ThenAccessibilityIsExplicit()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();

                Assert.That(root.DescendantNodes().OfType<FieldDeclarationSyntax>().Any(field => !HasAccessibility(field.Modifiers)), Is.False, $"{source}: fields must declare accessibility.");
                Assert.That(root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Any(property => property.ExplicitInterfaceSpecifier is null && !HasAccessibility(property.Modifiers)), Is.False, $"{source}: properties must declare accessibility.");
                Assert.That(root.DescendantNodes().OfType<ConstructorDeclarationSyntax>().Any(constructor => !HasAccessibility(constructor.Modifiers)), Is.False, $"{source}: constructors must declare accessibility.");
                Assert.That(root.DescendantNodes().OfType<EventDeclarationSyntax>().Any(declaration => !HasAccessibility(declaration.Modifiers)), Is.False, $"{source}: events must declare accessibility.");
            }
        }

        [Test]
        public void GivenProductionTypes_WhenChecked_ThenMembersFollowDeclaredOrder()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (TypeDeclarationSyntax type in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<TypeDeclarationSyntax>())
                {
                    int lastRank = -1;

                    foreach (MemberDeclarationSyntax member in type.Members)
                    {
                        int rank = GetMemberRank(member);
                        Assert.That(rank, Is.GreaterThanOrEqualTo(lastRank), $"{source}: member '{member.Kind()}' in '{type.Identifier.ValueText}' is out of declared order.");
                        lastRank = Math.Max(lastRank, rank);
                    }
                }
            }
        }

        [Test]
        public void GivenProductionTypes_WhenChecked_ThenFieldsAreGroupedAndOrderedByAccessibility()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (TypeDeclarationSyntax type in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<TypeDeclarationSyntax>())
                {
                    int lastGroup = -1;
                    int lastAccessibility = -1;

                    foreach (FieldDeclarationSyntax field in type.Members.OfType<FieldDeclarationSyntax>())
                    {
                        int group = GetFieldGroupRank(field);

                        if (group != lastGroup)
                        {
                            Assert.That(group, Is.GreaterThanOrEqualTo(lastGroup), $"{source}: field group order is invalid in '{type.Identifier.ValueText}'.");
                            lastGroup = group;
                            lastAccessibility = -1;
                        }

                        int accessibility = GetAccessibilityRank(field.Modifiers);
                        Assert.That(accessibility, Is.GreaterThanOrEqualTo(lastAccessibility), $"{source}: field accessibility order is invalid in '{type.Identifier.ValueText}'.");
                        lastAccessibility = accessibility;
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenConstantsAreNotPubliclyInlined()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (FieldDeclarationSyntax field in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<FieldDeclarationSyntax>()
                    .Where(field => field.Modifiers.Any(modifier => modifier.ValueText == "public" || modifier.ValueText == "protected")))
                {
                    Assert.That(field.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.ConstKeyword)), Is.False, $"{source}: public constant values must use a static property.");
                }
            }
        }

        [Test]
        public void GivenProductionTypes_WhenChecked_ThenLocalVariablesAreCamelCase()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (VariableDeclaratorSyntax variable in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<LocalDeclarationStatementSyntax>()
                    .SelectMany(statement => statement.Declaration.Variables))
                {
                    Assert.That(char.IsLower(variable.Identifier.ValueText[0]), Is.True, $"{source}: local '{variable.Identifier.ValueText}' must be camelCase.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenParametersAreCamelCase()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (ParameterSyntax parameter in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<ParameterSyntax>())
                {
                    Assert.That(char.IsLower(parameter.Identifier.ValueText[0]), Is.True, $"{source}: parameter '{parameter.Identifier.ValueText}' must be camelCase.");
                }
            }
        }

        [Test]
        public void GivenProductionTypes_WhenChecked_ThenPrivateInstanceFieldsAreCamelCase()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (TypeDeclarationSyntax type in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<TypeDeclarationSyntax>())
                {
                    foreach (FieldDeclarationSyntax field in type.Members.OfType<FieldDeclarationSyntax>().Where(field => IsPrivateInstance(field)))
                    {
                        foreach (VariableDeclaratorSyntax variable in field.Declaration.Variables)
                        {
                            Assert.That(char.IsLower(variable.Identifier.ValueText[0]), Is.True, $"{source}: private field '{variable.Identifier.ValueText}' must be camelCase.");
                            Assert.That(variable.Identifier.ValueText.StartsWith('_'), Is.False, $"{source}: private field '{variable.Identifier.ValueText}' must not use an underscore prefix.");
                        }
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNoPublicFieldsExist()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                Assert.That(EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<FieldDeclarationSyntax>()
                    .Any(field => field.Modifiers.Any(modifier => modifier.ValueText == "public" || modifier.ValueText == "protected")), Is.False, $"{source}: public fields are forbidden.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenInterfaceParameterNamesMatchImplementations()
        {
            Dictionary<string, string[]> interfaceParameters = BuildInterfaceParameters();
            Dictionary<string, string> interfaceNames = BuildInterfaceNames();

            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (ClassDeclarationSyntax declaration in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<ClassDeclarationSyntax>())
                {
                    if (declaration.BaseList is null)
                    {
                        continue;
                    }

                    string[] implementedInterfaces = declaration.BaseList.Types.Select(type => type.Type.ToString()).ToArray();

                    foreach (MethodDeclarationSyntax method in declaration.Members.OfType<MethodDeclarationSyntax>())
                    {
                        if (!interfaceParameters.TryGetValue(method.Identifier.ValueText, out string[] expectedParameters))
                        {
                            continue;
                        }

                        string[] parameters = method.ParameterList.Parameters.Select(parameter => parameter.Identifier.ValueText).ToArray();

                        string declaringInterface = interfaceNames.GetValueOrDefault(method.Identifier.ValueText, string.Empty);

                        if (!implementedInterfaces.Contains(declaringInterface))
                        {
                            continue;
                        }

                        Assert.That(parameters, Is.EqualTo(expectedParameters), $"{source}: '{declaration.Identifier.ValueText}.{method.Identifier.ValueText}' parameter names must match '{declaringInterface}'.");
                    }
                }
            }
        }

        private static Dictionary<string, string[]> BuildInterfaceParameters()
        {
            Dictionary<string, string[]> parameters = new();

            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (InterfaceDeclarationSyntax declaration in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<InterfaceDeclarationSyntax>())
                {
                    foreach (MethodDeclarationSyntax method in declaration.Members.OfType<MethodDeclarationSyntax>())
                    {
                        parameters[method.Identifier.ValueText] = method.ParameterList.Parameters.Select(parameter => parameter.Identifier.ValueText).ToArray();
                    }
                }
            }

            return parameters;
        }

        private static Dictionary<string, string> BuildInterfaceNames()
        {
            Dictionary<string, string> names = new();

            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (InterfaceDeclarationSyntax declaration in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<InterfaceDeclarationSyntax>())
                {
                    foreach (MethodDeclarationSyntax method in declaration.Members.OfType<MethodDeclarationSyntax>())
                    {
                        names[method.Identifier.ValueText] = declaration.Identifier.ValueText;
                    }
                }
            }

            return names;
        }

        private static bool HasAccessibility(SyntaxTokenList modifiers)
            => modifiers.Any(modifier => modifier.ValueText == "public"
                || modifier.ValueText == "protected"
                || modifier.ValueText == "internal"
                || modifier.ValueText == "private");

        private static bool IsPrivateInstance(FieldDeclarationSyntax field)
            => field.Modifiers.Any(modifier => modifier.ValueText == "private")
                && !field.Modifiers.Any(modifier => modifier.ValueText == "static" || modifier.ValueText == "const");

        private static int GetMemberRank(MemberDeclarationSyntax member)
            => member switch
            {
                FieldDeclarationSyntax => 0,
                PropertyDeclarationSyntax => 1,
                EventFieldDeclarationSyntax => 2,
                EventDeclarationSyntax => 2,
                ConstructorDeclarationSyntax => 3,
                MethodDeclarationSyntax => 4,
                _ => 5
            };

        private static int GetFieldGroupRank(FieldDeclarationSyntax field)
        {
            if (field.Modifiers.Any(modifier => modifier.ValueText == "const"))
            {
                return 0;
            }

            bool isStatic = field.Modifiers.Any(modifier => modifier.ValueText == "static");
            bool isReadonly = field.Modifiers.Any(modifier => modifier.ValueText == "readonly");

            if (isStatic && isReadonly)
            {
                return 1;
            }

            if (isStatic)
            {
                return 2;
            }

            if (isReadonly)
            {
                return 3;
            }

            return 4;
        }

        private static int GetAccessibilityRank(SyntaxTokenList modifiers)
        {
            if (modifiers.Any(modifier => modifier.ValueText == "public"))
            {
                return 0;
            }

            if (modifiers.Any(modifier => modifier.ValueText == "protected"))
            {
                return 2;
            }

            if (modifiers.Any(modifier => modifier.ValueText == "internal"))
            {
                return 3;
            }

            if (modifiers.Any(modifier => modifier.ValueText == "private"))
            {
                return 5;
            }

            return -1;
        }
    }
}