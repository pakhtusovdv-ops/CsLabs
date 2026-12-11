using NUnit.Framework;
using System;

namespace Sem1Lab07Tests
{
    [TestFixture]
    public class TreeParserTests
    {
        [Test]
        public void ParseAndPrint_SampleInput_MatchesExpected()
        {
            string[] input = {
                "A",
                "BEGIN B",
                "BEGIN C",
                "END",
                "BEGIN D",
                "END",
                "END",
                "BEGIN E",
                "END"
            };

            var root = TreeParser.Parse(input);
            string result = TreeParser.Print(root);

            string expected = 
                "A (2)\r\n" +
                "├─B (2)\r\n" +
                "│ ├─C (0)\r\n" +
                "│ └─D (0)\r\n" +
                "└─E (0)";
            
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Parse_EmptyInput_ReturnsEmptyNode()
        {
            string[] input = { };

            var root = TreeParser.Parse(input);

            Assert.That(root.Name, Is.EqualTo(string.Empty));
            Assert.That(root.Children, Is.Empty);
        }

        [Test]
        public void Parse_IgnoresEmptyLines_Correctly()
        {
            string[] input = {
                "Root",
                "",
                "   ",
                "BEGIN Child",
                "END",
                ""
            };

            var root = TreeParser.Parse(input);

            Assert.That(root.Name, Is.EqualTo("Root"));
            Assert.That(root.Children.Count, Is.EqualTo(1));
            Assert.That(root.Children[0].Name, Is.EqualTo("Child"));
        }

        [Test]
        public void Parse_DeepNesting_CorrectlyFormatted()
        {
            string[] input = {
                "Level1",
                "BEGIN Level2",
                "BEGIN Level3",
                "END",
                "END"
            };

            var root = TreeParser.Parse(input);
            string result = TreeParser.Print(root);

            string expected = 
                "Level1 (1)\r\n" +
                "└─Level2 (1)\r\n" +
                "  └─Level3 (0)";
            
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Parse_MultipleChildrenAtSameLevel_CorrectOrder()
        {
            string[] input = {
                "Root",
                "BEGIN A",
                "END",
                "BEGIN B",
                "END",
                "BEGIN C",
                "END"
            };

            var root = TreeParser.Parse(input);
            string result = TreeParser.Print(root);

            string expected = 
                "Root (3)\r\n" +
                "├─A (0)\r\n" +
                "├─B (0)\r\n" +
                "└─C (0)";
            
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}