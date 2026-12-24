using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Markdig.Tests
{
    public class ExerciseTests
    {
        [Test]

        [TestCase("```\nname = \"Dana\"\n```", "name = \"Dana\"\n")] // המקרה מהדיווח (אדום - הגרשיים נעלמים)
        [TestCase("```\nname = \"Dana\"\n```", "name = \"Dana\"\n")]     // גרשיים כפולות בבלוק קוד (המקרה מהדיווח)
        [TestCase("```\n<div class=\"x\">hi</div>\n```", "<div class=\"x\">hi</div>\n")] // תגית וגרשיים בתוך בלוק קוד
        [TestCase("```\n&quot;Dana&quot;\n```", "&quot;Dana&quot;\n")] // ישות HTML בתוך בלוק קוד
        [TestCase("```\nplain text\n```", "plain text\n")]             // המקרה היחיד שעובד (ירוק)
        public void ToPlainText_HtmlSpecialCharacters_DoesNotDropOrEscape(string markdown, string expected)
        {
            var result = Markdown.ToPlainText(markdown);

            Assert.AreEqual(expected, result);
        }
        [Test]
        public void CodeBlock_PlainText_PreservesHtmlChars_While_ToHtml_EscapesThem()
        {
            const string markdown = "```csharp\nvar s = \"a < b && c > d\";\n```";

            var plainText = Markdown.ToPlainText(markdown);
            var html = Markdown.ToHtml(markdown);

            Assert.That(plainText, Does.Contain("var s = \"a < b && c > d\";"));
            Assert.That(html, Does.Contain("&quot;a &lt; b &amp;&amp; c &gt; d&quot;"));
        }
        [Test]
        public void ParseEmptyDocumentWithTriviaDoesNotCrash()
        {
            // Act
            var document = Markdown.Parse("", trackTrivia: true);

            // Assert
            Assert.IsNotNull(document);
        }
        //[TestCase("\n")]
        [TestCase("\r\n")]
        public void LinkTitleKeepsSingleLineBreak(string newLine)
        {
            // Arrange
            var markdown = "[a](b 'one" + newLine + "two')";

            // Act
            var html = Markdown.ToHtml(markdown);

            // Assert
            Assert.AreEqual("<p><a href=\"b\" title=\"one" + newLine + "two\">a</a></p>\n", html);
        }
    }
}
