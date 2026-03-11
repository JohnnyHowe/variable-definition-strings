using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;

namespace JonathonOH.VariableDefinitionStrings.Tests
{
	public class DictionaryDefinition_GetValueString_Tests
	{
		[Test]
		public void EmptyDictionaryReturnsEmptyInitializer()
		{
			IDictionary input = new Dictionary<string, string>();

			string expected = "{ }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void SingleItemDictionaryFormatsEntry()
		{
			IDictionary input = new Dictionary<string, int>
			{
				{ "value1", 1234 }
			};

			string expected = "{ { \"value1\", 1234 } }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsDictionaryContentsAsValidCSharp()
		{
			IDictionary input = new Dictionary<string, int>
			{
				{ "value1", 1234 },
				{ "value2", 0 }
			};

			string expected = "{ { \"value1\", 1234 }, { \"value2\", 0 } }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsNonStringKeyValuePairs()
		{
			IDictionary input = new Dictionary<int, string>
			{
				{ 1, "alpha" }
			};

			string expected = "{ { 1, \"alpha\" } }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsNestedDictionaryValues()
		{
			IDictionary input = new Dictionary<string, Dictionary<string, int>>
			{
				{ "outer", new Dictionary<string, int> { { "inner", 7 } } }
			};

			string expected = "{ { \"outer\", new Dictionary<string, int> { { \"inner\", 7 } } } }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsListValues()
		{
			IDictionary input = new Dictionary<string, List<int>>
			{
				{ "numbers", new List<int> { 1, 2, 3 } }
			};

			string expected = "{ { \"numbers\", new List<int> { 1, 2, 3 } } }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsListOfDictionaries()
		{
			IDictionary input = new Dictionary<string, List<Dictionary<string, int>>>
			{
				{ "items", new List<Dictionary<string, int>> { new Dictionary<string, int> { { "inner", 7 } } } }
			};

			string expected = "{ { \"items\", new List<Dictionary<string, int>> { new Dictionary<string, int> { { \"inner\", 7 } } } } }";

			Assert.AreEqual(expected, input.GetValueString());
		}
	}
}
