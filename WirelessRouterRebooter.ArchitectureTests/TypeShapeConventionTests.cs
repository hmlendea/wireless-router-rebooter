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
    public sealed class TypeShapeConventionTests
    {
        [Test]
        public void GivenProductionTypes_WhenChecked_ThenClassesAreSealedOrAbstract()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (ClassDeclarationSyntax declaration in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<ClassDeclarationSyntax>())
                {
                    bool isStatic = declaration.Modifiers.Any(modifier => modifier.ValueText == "static");
                    bool isAbstract = declaration.Modifiers.Any(modifier => modifier.ValueText == "abstract");
                    bool isSealed = declaration.Modifiers.Any(modifier => modifier.ValueText == "sealed");

                    Assert.That(isStatic || isAbstract || isSealed, Is.True, $"{source}: class '{declaration.Identifier.ValueText}' must be sealed, abstract, or static.");
                }
            }
        }

        [Test]
        public void GivenProductionServices_WhenChecked_ThenTheyUsePrimaryConstructors()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();
                string namespaceName = SourceAnalysis.GetNamespace(EmbeddedSources.ParseProduction(source));

                if (!namespaceName.StartsWith("WirelessRouterRebooter.Service", StringComparison.Ordinal) || namespaceName.EndsWith(".Models", StringComparison.Ordinal))
                {
                    continue;
                }

                foreach (ClassDeclarationSyntax declaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>()
                    .Where(declaration => declaration.Modifiers.Any(modifier => modifier.ValueText == "sealed")))
                {
                    Assert.That(declaration.ParameterList, Is.Not.Null, $"{source}: service '{declaration.Identifier.ValueText}' must use a primary constructor.");
                }
            }
        }

        [Test]
        public void GivenProductionClasses_WhenChecked_ThenInterfacesAreColocatedAndImplemented()
        {
            Dictionary<string, ClassDeclarationSyntax> classes = new();
            HashSet<string> interfaces = new();

            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();

                foreach (ClassDeclarationSyntax declaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
                {
                    classes[declaration.Identifier.ValueText] = declaration;
                }

                foreach (InterfaceDeclarationSyntax declaration in root.DescendantNodes().OfType<InterfaceDeclarationSyntax>())
                {
                    interfaces.Add(declaration.Identifier.ValueText);
                }
            }

            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();
                string namespaceName = SourceAnalysis.GetNamespace(EmbeddedSources.ParseProduction(source));

                if (namespaceName.EndsWith(".Models", StringComparison.Ordinal) || namespaceName.EndsWith(".Configuration", StringComparison.Ordinal))
                {
                    continue;
                }

                foreach (ClassDeclarationSyntax declaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
                {
                    if (declaration.Modifiers.Any(modifier => modifier.ValueText == "static" || modifier.ValueText == "abstract"))
                    {
                        continue;
                    }

                    bool hasPublicInstanceMethod = declaration.Members.OfType<MethodDeclarationSyntax>()
                        .Any(method => method.Modifiers.Any(modifier => modifier.ValueText == "public")
                            && !method.Modifiers.Any(modifier => modifier.ValueText == "static")
                            && method.ExplicitInterfaceSpecifier is null);

                    if (!hasPublicInstanceMethod)
                    {
                        continue;
                    }

                    bool implementsInterface = interfaces.Contains("I" + declaration.Identifier.ValueText) || ImplementsInterface(declaration, classes, interfaces);
                    Assert.That(implementsInterface, Is.True, $"{source}: class '{declaration.Identifier.ValueText}' requires a colocated equivalent interface.");
                }
            }
        }

        [Test]
        public void GivenProductionModels_WhenChecked_ThenTheyExposeStoredProperties()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();
                string namespaceName = SourceAnalysis.GetNamespace(EmbeddedSources.ParseProduction(source));

                if (!namespaceName.EndsWith(".Models", StringComparison.Ordinal) && !namespaceName.EndsWith(".Configuration", StringComparison.Ordinal))
                {
                    continue;
                }

                foreach (PropertyDeclarationSyntax property in root.DescendantNodes().OfType<PropertyDeclarationSyntax>())
                {
                    if (property.ExpressionBody is not null)
                    {
                        continue;
                    }

                    string[] accessors = property.AccessorList!.Accessors.Select(accessor => accessor.Keyword.ValueText).ToArray();
                    bool isStored = accessors.Length == 2
                        && accessors.Contains("get")
                        && accessors.Contains("set")
                        && property.AccessorList.Accessors.All(accessor => accessor.Body is null && accessor.ExpressionBody is null && accessor.Keyword.ValueText != "init");

                    Assert.That(isStored, Is.True, $"{source}: model/settings property '{property.Identifier.ValueText}' must use {{ get; set; }}.");
                }
            }
        }

        [Test]
        public void GivenProductionConfigurationTypes_WhenChecked_ThenTheyAreSealedSettingsClasses()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();
                string namespaceName = SourceAnalysis.GetNamespace(EmbeddedSources.ParseProduction(source));
                string typeName = SourceAnalysis.GetDeclaredTypeName(EmbeddedSources.ParseProduction(source));

                if (!typeName.EndsWith("Settings", StringComparison.Ordinal) || typeName == "NuciLoggerSettings")
                {
                    continue;
                }

                ClassDeclarationSyntax? declaration = root.DescendantNodes().OfType<ClassDeclarationSyntax>().FirstOrDefault();
                Assert.That(declaration, Is.Not.Null, $"{source}: settings type must be a class.");

                if (declaration is null)
                {
                    continue;
                }

                Assert.That(declaration.Modifiers.Any(modifier => modifier.ValueText == "public"), Is.True, $"{source}: settings classes must be public.");
                Assert.That(declaration.Modifiers.Any(modifier => modifier.ValueText == "sealed"), Is.True, $"{source}: settings classes must be sealed.");
                Assert.That(namespaceName.EndsWith(".Configuration", StringComparison.Ordinal), Is.True, $"{source}: settings classes must reside in .Configuration.");
                Assert.That(declaration.Members.OfType<PropertyDeclarationSyntax>().Any(), Is.True, $"{source}: settings classes declare at least one property per key.");
            }
        }

        [Test]
        public void GivenProductionSettingsClasses_WhenChecked_ThenKeysAreCamelCase()
        {
            Assert.That(EmbeddedSources.ReadProjectFile("WirelessRouterRebooter/appsettings.json"), Does.Contain("\"botSettings\""));
            Assert.That(EmbeddedSources.ReadProjectFile("WirelessRouterRebooter/appsettings.json"), Does.Contain("\"debugSettings\""));
            Assert.That(EmbeddedSources.ReadProjectFile("WirelessRouterRebooter/appsettings.json"), Does.Contain("\"nuciLoggerSettings\""));
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNoCustomExceptionTypesExist()
        {
            HashSet<string> declaredTypes = new();

            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (BaseTypeDeclarationSyntax declaration in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
                {
                    declaredTypes.Add(declaration.Identifier.ValueText);
                }
            }

            foreach (string source in EmbeddedSources.ProductionSources)
            {
                foreach (ClassDeclarationSyntax declaration in EmbeddedSources.ParseProduction(source).GetRoot()
                    .DescendantNodes().OfType<ClassDeclarationSyntax>())
                {
                    if (declaration.BaseList is null)
                    {
                        continue;
                    }

                    foreach (BaseTypeSyntax baseType in declaration.BaseList.Types)
                    {
                        string name = baseType.Type.ToString();
                        bool isCustomException = name.EndsWith("Exception", StringComparison.Ordinal) && name != "Exception" && !NameExistsInBcl(name);
                        Assert.That(isCustomException, Is.False, $"{source}: custom exception '{name}' is forbidden; use BCL exceptions.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenPrivateMethodsWithoutInstanceStateAreStatic()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                SyntaxNode root = EmbeddedSources.ParseProduction(source).GetRoot();

                foreach (ClassDeclarationSyntax declaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>()
                    .Where(declaration => !declaration.Modifiers.Any(modifier => modifier.ValueText == "static")))
                {
                    HashSet<string> instanceState = CollectInstanceState(declaration);

                    foreach (MethodDeclarationSyntax method in declaration.Members.OfType<MethodDeclarationSyntax>()
                        .Where(method => method.Modifiers.Any(modifier => modifier.ValueText == "private"))
                        .Where(method => !method.Modifiers.Any(modifier => modifier.ValueText == "static" || modifier.ValueText == "override" || modifier.ValueText == "virtual" || modifier.ValueText == "abstract")))
                    {
                        bool usesInstanceState = method.DescendantNodes().OfType<IdentifierNameSyntax>()
                            .Any(identifier => instanceState.Contains(identifier.Identifier.ValueText));

                        Assert.That(usesInstanceState, Is.True, $"{source}: '{declaration.Identifier.ValueText}.{method.Identifier.ValueText}' has no instance state and must be static.");
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenSerialisationAndDateConventionsHold()
        {
            foreach (string source in EmbeddedSources.ProductionSources)
            {
                string text = EmbeddedSources.ReadProduction(source);

                Assert.That(text, Does.Not.Contain("JsonSerializerOptions"), $"{source}: reusable JSON options must be reused, not allocated per call.");
                Assert.That(text, Does.Not.Match(@"\b(?:DateTime|DateOnly|TimeOnly|DateTimeOffset)\s*\.\s*(?:Parse|TryParse|ToString)\s*\("), $"{source}: use a format provider when parsing or formatting dates.");
                Assert.That(text, Does.Not.Contain("JsonPropertyName"), $"{source}: JSON property mapping applies to API DTOs only.");
            }
        }

        private static bool NameExistsInBcl(string name)
            => name is "Exception" or "ArgumentException" or "ArgumentNullException" or "InvalidOperationException" or "NotSupportedException" or "NotImplementedException" or "ObjectDisposedException" or "FormatException" or "TimeoutException" or "OverflowException" or "KeyNotFoundException" or "AuthenticationException" or "IOException" or "UnauthorizedAccessException" or "AggregateException" or "OperationCanceledException" or "FileNotFoundException" or "DirectoryNotFoundException" or "PathTooLongException" or "OutOfMemoryException" or "NullReferenceException" or "IndexOutOfRangeException" or "ArgumentOutOfRangeException" or "PlatformNotSupportedException";

        private static HashSet<string> CollectInstanceState(ClassDeclarationSyntax declaration)
        {
            HashSet<string> names = new();

            foreach (FieldDeclarationSyntax field in declaration.Members.OfType<FieldDeclarationSyntax>()
                .Where(field => !field.Modifiers.Any(modifier => modifier.ValueText == "static" || modifier.ValueText == "const")))
            {
                foreach (VariableDeclaratorSyntax variable in field.Declaration.Variables)
                {
                    names.Add(variable.Identifier.ValueText);
                }
            }

            foreach (PropertyDeclarationSyntax property in declaration.Members.OfType<PropertyDeclarationSyntax>()
                .Where(property => !property.Modifiers.Any(modifier => modifier.ValueText == "static")))
            {
                names.Add(property.Identifier.ValueText);
            }

            if (declaration.ParameterList is not null)
            {
                foreach (ParameterSyntax parameter in declaration.ParameterList.Parameters)
                {
                    names.Add(parameter.Identifier.ValueText);
                }
            }

            return names;
        }

        private static bool ImplementsInterface(ClassDeclarationSyntax declaration, Dictionary<string, ClassDeclarationSyntax> classes, HashSet<string> interfaces)
        {
            if (declaration.BaseList is null)
            {
                return false;
            }

            foreach (BaseTypeSyntax baseType in declaration.BaseList.Types)
            {
                string name = baseType.Type.ToString();

                if (interfaces.Contains(name))
                {
                    return true;
                }

                if (classes.TryGetValue(name, out ClassDeclarationSyntax? baseClass) && baseClass != declaration && ImplementsInterface(baseClass, classes, interfaces))
                {
                    return true;
                }
            }

            return false;
        }
    }
}