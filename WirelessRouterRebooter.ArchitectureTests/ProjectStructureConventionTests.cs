using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

namespace WirelessRouterRebooter.ArchitectureTests
{
    [TestFixture]
    public sealed class ProjectStructureConventionTests
    {
        private static string[] ProjectPaths => new[]
        {
            "WirelessRouterRebooter/WirelessRouterRebooter.csproj",
            "WirelessRouterRebooter.UnitTests/WirelessRouterRebooter.UnitTests.csproj",
            "WirelessRouterRebooter.ArchitectureTests/WirelessRouterRebooter.ArchitectureTests.csproj",
            "WirelessRouterRebooter.IntegrationTests/WirelessRouterRebooter.IntegrationTests.csproj"
        };

        [Test]
        public void GivenEveryProject_WhenRead_ThenRequiredPropertiesAreDeclared()
        {
            foreach (string path in ProjectPaths)
            {
                Dictionary<string, string> properties = ReadProperties(path);

                Assert.That(properties.GetValueOrDefault("TargetFramework"), Is.EqualTo("net10.0"), $"{path}: target framework.");
                Assert.That(properties.GetValueOrDefault("ImplicitUsings"), Is.EqualTo("disable"), $"{path}: implicit usings.");
                Assert.That(properties.GetValueOrDefault("LangVersion"), Is.EqualTo("latest"), $"{path}: language version.");
                Assert.That(properties.GetValueOrDefault("Nullable"), Is.EqualTo("enable"), $"{path}: nullable references.");
                Assert.That(properties.GetValueOrDefault("IsPackable"), Is.EqualTo("false"), $"{path}: packability.");
            }
        }

        [Test]
        public void GivenEveryTestProject_WhenRead_ThenTestFlagsAreDeclared()
        {
            foreach (string path in ProjectPaths.Where(path => path.Contains("Tests", StringComparison.Ordinal)))
            {
                Dictionary<string, string> properties = ReadProperties(path);

                Assert.That(properties.GetValueOrDefault("IsTestProject"), Is.EqualTo("true"), $"{path}: IsTestProject.");
                Assert.That(properties.GetValueOrDefault("ExcludeFromCodeCoverage"), Is.EqualTo("true"), $"{path}: ExcludeFromCodeCoverage.");
            }
        }

        [Test]
        public void GivenEveryProject_WhenRead_ThenPackageReferencesAreAlphabetised()
        {
            foreach (string path in ProjectPaths)
            {
                string[] packages = XDocument.Parse(EmbeddedSources.ReadProjectFile(path))
                    .Descendants("PackageReference")
                    .Select(reference => reference.Attribute("Include")?.Value ?? string.Empty)
                    .ToArray();

                Assert.That(packages, Is.EqualTo(packages.OrderBy(package => package, StringComparer.Ordinal).ToArray()), $"{path}: package references must be alphabetised.");
            }
        }

        [Test]
        public void GivenEveryProject_WhenRead_ThenItReferencesTheProductionProject()
        {
            foreach (string path in ProjectPaths.Where(path => path.Contains("Tests", StringComparison.Ordinal)))
            {
                XDocument project = XDocument.Parse(EmbeddedSources.ReadProjectFile(path));

                Assert.That(project.Descendants("ProjectReference").Any(reference => (reference.Attribute("Include")?.Value ?? string.Empty).Contains("WirelessRouterRebooter.csproj", StringComparison.Ordinal)), Is.True, $"{path}: must reference the production project.");
            }
        }

        [Test]
        public void GivenSolutionFile_WhenRead_ThenItIsSdkStyleWithoutDeclarationOrVersion()
        {
            string solution = EmbeddedSources.ReadProjectFile("WirelessRouterRebooter.slnx");

            Assert.That(solution.TrimStart().StartsWith("<?xml", StringComparison.Ordinal), Is.False, "The solution must not declare XML.");
            Assert.That(solution, Does.Not.Contain("<Version>"), "The solution must not declare Version.");

            XDocument document = XDocument.Parse(solution);
            Assert.That(document.Root!.Name.LocalName, Is.EqualTo("Solution"));
            Assert.That(document.Root.Attributes(), Is.Empty, "The Solution element must not have attributes.");
        }

        [Test]
        public void GivenSolutionFile_WhenRead_ThenProjectElementsDeclareOnlyPath()
        {
            XDocument document = XDocument.Parse(EmbeddedSources.ReadProjectFile("WirelessRouterRebooter.slnx"));

            foreach (XElement project in document.Descendants("Project"))
            {
                string[] attributes = project.Attributes().Select(attribute => attribute.Name.LocalName).ToArray();

                Assert.That(attributes, Is.EqualTo(new[] { "Path" }), "Project elements declare only Path.");
            }
        }

        [Test]
        public void GivenSolutionFile_WhenRead_ThenProjectsAreOrderedByRole()
        {
            string[] paths = XDocument.Parse(EmbeddedSources.ReadProjectFile("WirelessRouterRebooter.slnx"))
                .Descendants("Project")
                .Select(project => project.Attribute("Path")?.Value ?? string.Empty)
                .ToArray();

            Assert.That(paths, Has.Length.EqualTo(4));
            Assert.That(paths[0], Does.Contain("WirelessRouterRebooter.csproj"));
            Assert.That(paths[1], Does.Contain("UnitTests.csproj"));
            Assert.That(paths[2], Does.Contain("ArchitectureTests.csproj"));
            Assert.That(paths[3], Does.Contain("IntegrationTests.csproj"));
        }

        [Test]
        public void GivenSolutionFile_WhenRead_ThenProjectsResideInMatchingFoldersWithoutSourceNesting()
        {
            foreach (string path in XDocument.Parse(EmbeddedSources.ReadProjectFile("WirelessRouterRebooter.slnx"))
                .Descendants("Project")
                .Select(project => project.Attribute("Path")?.Value ?? string.Empty))
            {
                Assert.That(path.Contains("/src/", StringComparison.Ordinal), Is.False, $"{path}: src nesting is forbidden.");

                string[] segments = path.Split('/');
                string folder = segments[0];
                string fileName = segments[1];
                string stem = fileName.Substring(0, fileName.LastIndexOf('.'));

                Assert.That(folder, Is.EqualTo(stem), $"{path}: project folder must match the project name.");
            }
        }

        [Test]
        public void GivenApplicationSettings_WhenRead_ThenKeysAreCamelCase()
        {
            string settings = EmbeddedSources.ReadProjectFile("WirelessRouterRebooter/appsettings.json");

            Assert.That(settings, Does.Contain("\"botSettings\""));
            Assert.That(settings, Does.Contain("\"debugSettings\""));
            Assert.That(settings, Does.Contain("\"nuciLoggerSettings\""));
            Assert.That(settings, Does.Not.Contain("\"BotSettings\""));
            Assert.That(settings, Does.Not.Contain("\"DebugSettings\""));
        }

        [Test]
        public void GivenArchitectureTestProject_WhenRead_ThenSourceResourcesAreEmbedded()
        {
            XDocument project = XDocument.Parse(EmbeddedSources.ReadProjectFile("WirelessRouterRebooter.ArchitectureTests/WirelessRouterRebooter.ArchitectureTests.csproj"));
            string[] logicalNames = project.Descendants("EmbeddedResource")
                .Select(resource => resource.Element("LogicalName")?.Value ?? string.Empty)
                .ToArray();

            Assert.That(logicalNames, Does.Contain("ProductionSources/%(RecursiveDir)%(Filename)%(Extension)"), "Production sources must be embedded.");
            Assert.That(logicalNames, Does.Contain("UnitTestSources/%(RecursiveDir)%(Filename)%(Extension)"), "Unit-test sources must be embedded.");
            Assert.That(logicalNames, Does.Contain("IntegrationTestSources/%(RecursiveDir)%(Filename)%(Extension)"), "Integration-test sources must be embedded.");
            Assert.That(logicalNames, Does.Contain("ProjectFiles/WirelessRouterRebooter.slnx"), "The solution must be embedded.");
            Assert.That(logicalNames, Does.Contain("ProjectFiles/WirelessRouterRebooter/appsettings.json"), "The settings file must be embedded.");
        }

        private static Dictionary<string, string> ReadProperties(string path)
            => XDocument.Parse(EmbeddedSources.ReadProjectFile(path))
                .Descendants("PropertyGroup")
                .SelectMany(group => group.Elements())
                .GroupBy(element => element.Name.LocalName)
                .ToDictionary(group => group.Key, group => group.Last().Value);
    }
}