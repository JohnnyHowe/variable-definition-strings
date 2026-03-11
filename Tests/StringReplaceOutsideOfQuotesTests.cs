using NUnit.Framework;

namespace JonathonOH.VariableDefinitionStrings
{
	public static class StringReplaceOutsideOfQuotesTests
	{
		[Test]
		public static void SingleComma_ReplacedWithNewLine()
		{
			AssertExpected(
				"item1\nitem2",
				"item1,item2",
				",",
				"\n"
			);
		}

		[Test]
		public static void SingleCommaInQuote_NotReplacedWithNewLine()
		{
			AssertExpected(
				"item1 ',' item2",
				"item1 ',' item2",
				",",
				"\n"
			);
		}

		[Test]
		public static void SingleCommaInDoubleQuote_NotReplacedWithNewLine()
		{
			AssertExpected(
				"item1 \",\" item2",
				"item1 \",\" item2",
				",",
				"\n"
			);
		}

		[Test]
		public static void SingleQuotesInsideDoubleQuotes_CommaNotReplaced()
		{
			AssertExpected(
				"item1 \"','\" item2",
				"item1 \"','\" item2",
				",",
				"\n"
			);
		}

		[Test]
		public static void DoubleQuotesInsideSingleQuotes_CommaNotReplaced()
		{
			AssertExpected(
				"item1 '\",\"' item2",
				"item1 '\",\"' item2",
				",",
				"\n"
			);
		}

		private static void AssertExpected(string expected, string input, string searchTerm, string replacement)
		{
			string actual = input.ReplaceOutsideOfQuotes(searchTerm, replacement);
			Assert.AreEqual(expected, actual, GetComparisonMessage(expected, actual, input));
		}

		private static string GetComparisonMessage(string expected, string actual, string input)
		{
			return $"Input ---------------------\n{input}\nExpected ----------------\n{expected}\nGot ----------------------\n{actual}";
		}
	}
}
