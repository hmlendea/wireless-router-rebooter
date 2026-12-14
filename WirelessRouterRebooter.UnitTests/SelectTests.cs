using NUnit.Framework;

using NuciWeb;

namespace WirelessRouterRebooter.UnitTests
{
    [TestFixture]
    public sealed class SelectTests
    {
        [TestCase("abc", "//*[@id='abc']")]
        [TestCase("", "//*[@id='']")]
        [TestCase("two words", "//*[@id='two words']")]
        [TestCase("a/b", "//*[@id='a/b']")]
        [TestCase("attr='x'", "//*[@id='attr='x'']")]
        public void GivenId_WhenSelectingById_ThenXPathIsBuilt(string id, string expected)
        {
            Assert.That(Select.ById(id), Is.EqualTo(expected));
        }

        [TestCase("field", "//*[@name='field']")]
        [TestCase("", "//*[@name='']")]
        [TestCase("two words", "//*[@name='two words']")]
        public void GivenName_WhenSelectingByName_ThenXPathIsBuilt(string name, string expected)
        {
            Assert.That(Select.ByName(name), Is.EqualTo(expected));
        }

        [TestCase("/html/body/div", "/html/body/div")]
        [TestCase("", "")]
        [TestCase("two words", "two words")]
        [TestCase("//button[not(@disabled)]", "//button[not(@disabled)]")]
        public void GivenXPath_WhenSelectingByXPath_ThenItIsReturnedVerbatim(string xpath, string expected)
        {
            Assert.That(Select.ByXPath(xpath), Is.EqualTo(expected));
        }

        [TestCase("abc", "//*[contains(concat(' ', normalize-space(@class), ' '), ' abc ')]")]
        [TestCase("", "//*[contains(concat(' ', normalize-space(@class), ' '), '  ')]")]
        [TestCase("two words", "//*[contains(concat(' ', normalize-space(@class), ' '), ' two words ')]")]
        public void GivenClass_WhenSelectingByClass_ThenXPathIsBuilt(string className, string expected)
        {
            Assert.That(Select.ByClass(className), Is.EqualTo(expected));
        }

        [TestCase("abc", "//*[text()='abc' or @value='abc']")]
        [TestCase("", "//*[text()='' or @value='']")]
        public void GivenValue_WhenSelectingByExactValue_ThenXPathIsBuilt(string value, string expected)
        {
            Assert.That(Select.ByExactValue(value), Is.EqualTo(expected));
        }

        [TestCase("abc", "//*[contains(text(), 'abc') or contains(@value, 'abc')]")]
        [TestCase("", "//*[contains(text(), '') or contains(@value, '')]")]
        public void GivenValue_WhenSelectingByPartialValue_ThenXPathIsBuilt(string value, string expected)
        {
            Assert.That(Select.ByPartialValue(value), Is.EqualTo(expected));
        }

        [TestCase("ById", "//*[@id='']")]
        [TestCase("ByName", "//*[@name='']")]
        public void GivenNullIdOrName_WhenSelecting_ThenEmptyXPathIsBuilt(string methodName, string expected)
        {
            string result = methodName == "ById" ? Select.ById(null) : Select.ByName(null);

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void GivenNullXPath_WhenSelectingByXPath_ThenNullIsReturned()
        {
            Assert.That(Select.ByXPath(null), Is.Null);
        }

        [Test]
        public void GivenNullClass_WhenSelectingByClass_ThenEmptyClassXPathIsBuilt()
        {
            Assert.That(
                Select.ByClass(null),
                Is.EqualTo("//*[contains(concat(' ', normalize-space(@class), ' '), '  ')]"));
        }

        [Test]
        public void GivenNullValue_WhenSelectingByExactValue_ThenEmptyDeadXPathIsBuilt()
        {
            Assert.That(Select.ByExactValue(null), Is.EqualTo("//*[text()='' or @value='']"));
        }

        [Test]
        public void GivenNullValue_WhenSelectingByPartialValue_ThenEmptyDeadXPathIsBuilt()
        {
            Assert.That(Select.ByPartialValue(null), Is.EqualTo("//*[contains(text(), '') or contains(@value, '')]"));
        }
    }
}
