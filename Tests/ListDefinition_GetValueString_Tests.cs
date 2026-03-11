using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;

namespace JonathonOH.VariableDefinitionStrings.Tests
{
	public class ListDefinition_GetValueString_Tests
	{
		[Test]
		public void EmptyListReturnsEmptyInitializer()
		{
			IList input = new List<string>();

			string expected = "{ }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void SingleItemListFormatsEntry()
		{
			IList input = new List<int>
			{
				1234
			};

			string expected = "{ 1234 }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsListContentsAsValidCSharp()
		{
			IList input = new List<int>
			{
				1234,
				0
			};

			string expected = "{ 1234, 0 }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsNonStringValues()
		{
			IList input = new List<string>
			{
				"alpha"
			};

			string expected = "{ \"alpha\" }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsNestedDictionaryValues()
		{
			IList input = new List<Dictionary<string, int>>
			{
				new Dictionary<string, int> { { "inner", 7 } }
			};

			string expected = "{ new Dictionary<string, int> { { \"inner\", 7 } } }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsDictionaryWithListValues()
		{
			IList input = new List<Dictionary<string, List<int>>>
			{
				new Dictionary<string, List<int>> { { "numbers", new List<int> { 1, 2 } } }
			};

			string expected = "{ new Dictionary<string, List<int>> { { \"numbers\", new List<int> { 1, 2 } } } }";

			Assert.AreEqual(expected, input.GetValueString());
		}

		[Test]
		public void FormatsDictionaryWithNestedDictionaryValues()
		{
			IList input = new List<Dictionary<string, Dictionary<string, int>>>
			{
				new Dictionary<string, Dictionary<string, int>> { { "outer", new Dictionary<string, int> { { "inner", 7 } } } }
			};

			string expected = "{ new Dictionary<string, Dictionary<string, int>> { { \"outer\", new Dictionary<string, int> { { \"inner\", 7 } } } } }";

			Assert.AreEqual(expected, input.GetValueString());
		}
	}
}
