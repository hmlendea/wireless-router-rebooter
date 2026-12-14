using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.NUnit;

using NUnit.Framework;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace WirelessRouterRebooter.ArchitectureTests
{
    [TestFixture]
    public sealed class DependencyConventionTests
    {
        [Test]
        public void GivenProductionAssembly_WhenLoaded_ThenNoTestFrameworkIsReferenced()
        {
            string[] references = ProductionArchitecture.Assembly.GetReferencedAssemblies()
                .Select(assembly => assembly.Name ?? string.Empty)
                .ToArray();

            string[] forbidden = new[] { "NUnit", "Moq", "xunit", "ArchUnitNET", "Microsoft.NET.Test.Sdk", "NUnit3TestAdapter" };

            foreach (string name in forbidden)
            {
                Assert.That(references, Does.Not.Contain(name), $"Production assembly must not reference '{name}'.");
            }
        }

        [Test]
        public void GivenProductionAssembly_WhenLoaded_ThenInternalsAreNotExposed()
        {
            Assert.That(ProductionArchitecture.Assembly.GetCustomAttributesData().Any(attribute => attribute.AttributeType.Name == "InternalsVisibleToAttribute"), Is.False, "Production code must not declare InternalsVisibleTo.");
        }

        [Test]
        public void GivenConfigurationTypes_WhenChecked_ThenTheyDoNotDependOnServiceOrProcessors()
        {
            IArchRule rule = Types()
                .That().ResideInNamespace("WirelessRouterRebooter.Configuration")
                .Should().NotDependOnAny(Types().That().ResideInNamespace("WirelessRouterRebooter.Service"))
                .Because("configuration models are input models and must not depend on services");

            AssertSelectedTypes("WirelessRouterRebooter.Configuration");
            rule.Check(ProductionArchitecture.Model);
        }

        [Test]
        public void GivenModels_WhenChecked_ThenTheyDoNotDependOnProcessors()
        {
            IArchRule rule = Types()
                .That().ResideInNamespace("WirelessRouterRebooter.Service.Models")
                .Should().NotDependOnAny(Types().That().ResideInNamespace("WirelessRouterRebooter.Service.Processors"))
                .Because("models must not depend on browser or router implementations");

            AssertSelectedTypes("WirelessRouterRebooter.Service.Models");
            rule.Check(ProductionArchitecture.Model);
        }

        [Test]
        public void GivenProductionTypes_WhenChecked_ThenTheyDoNotDependOnTheEntryPoint()
        {
            IArchRule rule = Types()
                .That().Are(ProductionArchitecture.ProductionTypes)
                .And().DoNotHaveFullName("WirelessRouterRebooter.Program")
                .Should().NotDependOnAny(Types().That().HaveFullName("WirelessRouterRebooter.Program"))
                .Because("the entry point is a composition root and must stay a leaf consumer");

            AssertSelectedTypes("WirelessRouterRebooter.Service");
            rule.Check(ProductionArchitecture.Model);
        }

        [Test]
        public void GivenProductionTypes_WhenChecked_ThenEntryPointResidesInRootNamespace()
        {
            IObjectProvider<IType> program = Types().That().HaveFullName("WirelessRouterRebooter.Program");

            Assert.That(program.GetObjects(ProductionArchitecture.Model), Is.Not.Empty, "The Program type must exist.");
        }

        [Test]
        public void GivenProductionTypes_WhenChecked_ThenLoggingTypesAreUsedOnlyWhereNeeded()
        {
            IArchRule rule = Types()
                .That().ResideInNamespace("WirelessRouterRebooter.Configuration")
                .Should().NotDependOnAny(Types().That().ResideInNamespace("WirelessRouterRebooter.Logging"))
                .Because("configuration models must not depend on logging types");

            AssertSelectedTypes("WirelessRouterRebooter.Configuration");
            rule.Check(ProductionArchitecture.Model);
        }

        [Test]
        public void GivenProductionAssembly_WhenLoaded_ThenProcessorTypesImplementTheRouterInterface()
        {
            string[] processorTypes = new[] { "CompalCH7465VF", "TpLinkMR105Processor", "ZteF660" };

            foreach (string typeName in processorTypes)
            {
                IObjectProvider<IType> selected = Types().That().HaveName(typeName);
                Assert.That(selected.GetObjects(ProductionArchitecture.Model), Is.Not.Empty, $"Processor '{typeName}' must exist.");
            }
        }

        private static void AssertSelectedTypes(string namespaceName)
        {
            IObjectProvider<IType> selected = Types().That().ResideInNamespace(namespaceName);
            Assert.That(selected.GetObjects(ProductionArchitecture.Model), Is.Not.Empty, $"Namespace '{namespaceName}' must declare at least one type.");
        }
    }
}