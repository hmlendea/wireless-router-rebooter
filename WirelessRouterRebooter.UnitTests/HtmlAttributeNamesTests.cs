using NUnit.Framework;

using NuciWeb;

namespace WirelessRouterRebooter.UnitTests
{
    [TestFixture]
    public sealed class HtmlAttributeNamesTests
    {
        [Test]
        public void GivenHtmlAttributeNames_WhenReadingValues_ThenCanonicalNamesAreExposed()
        {
            Assert.That(HtmlAttributeNames.Id, Is.EqualTo("id"));
            Assert.That(HtmlAttributeNames.Name, Is.EqualTo("name"));
            Assert.That(HtmlAttributeNames.Class, Is.EqualTo("class"));
            Assert.That(HtmlAttributeNames.Value, Is.EqualTo("value"));
            Assert.That(HtmlAttributeNames.Style, Is.EqualTo("style"));
            Assert.That(HtmlAttributeNames.Hyperlink, Is.EqualTo("href"));
            Assert.That(HtmlAttributeNames.Source, Is.EqualTo("src"));
        }

        [Test]
        public void GivenHtmlAttributeNames_WhenReadingValues_ThenEachIsLowercaseAndNonEmpty()
        {
            string[] names =
            [
                HtmlAttributeNames.Id,
                HtmlAttributeNames.Name,
                HtmlAttributeNames.Class,
                HtmlAttributeNames.Value,
                HtmlAttributeNames.Style,
                HtmlAttributeNames.Hyperlink,
                HtmlAttributeNames.Source
            ];

            Assert.That(names, Is.All.Not.Empty);

            foreach (string name in names)
            {
                Assert.That(name, Is.EqualTo(name.ToLowerInvariant()));
            }
        }

        [Test]
        public void GivenHtmlAttributeNames_WhenReadingValues_ThenTheyAreAllDistinct()
        {
            string[] names =
            [
                HtmlAttributeNames.Id,
                HtmlAttributeNames.Name,
                HtmlAttributeNames.Class,
                HtmlAttributeNames.Value,
                HtmlAttributeNames.Style,
                HtmlAttributeNames.Hyperlink,
                HtmlAttributeNames.Source
            ];

            Assert.That(names, Is.Unique);
        }
    }
}