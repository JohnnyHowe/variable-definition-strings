using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;

namespace JonathonOH.VariableDefinitionStrings.Tests
{
	public class DictionaryDefinition_ToDefinition_Tests
	{
		[Test]
		public void EmptyDictionary_ResultsIn_SingleLine()
		{
			IDictionary input = new Dictionary<string, int>();
			string expected = "new Dictionary<string, int> { }";
			AssertExpected(expected, input);
		}

		[Test]
		public void SingleItem_ResultsIn_MultipleLines()
		{
			IDictionary input = new Dictionary<string, int>
			{
				{ "value1", 1234 }
			};

			string expected = string.Join(System.Environment.NewLine, new[]
			{
				"new Dictionary<string, int>",
				"{",
				"\t{ \"value1\", 1234 }",
				"}"
			});
			AssertExpected(expected, input);
		}

		[Test]
		public void MultipleItems_ResultsIn_MultipleLines()
		{
			IDictionary input = new Dictionary<string, int>
			{
				{ "value1", 1234 },
				{ "value2", 0 }
			};

			string expected = string.Join(System.Environment.NewLine, new[]
			{
				"new Dictionary<string, int>",
				"{",
				"\t{ \"value1\", 1234 },",
				"\t{ \"value2\", 0 }",
				"}"
			});
			AssertExpected(expected, input);
		}

		[Test]
		public void SingleEmptyNestedDictionary()
		{
			IDictionary input = new Dictionary<string, Dictionary<string, string>>
			{
				{"key1", new Dictionary<string, string> {}}
			};

			string expected = string.Join(System.Environment.NewLine, new[]
			{
				"new Dictionary<string, Dictionary<string, string>>",
				"{",
				"\t{ \"key1\", new Dictionary<string, string> { } }",
				"}"
			});
			AssertExpected(expected, input);
		}

		[Test]
		public void SingleNestedDictionaryWithOneItem()
		{
			IDictionary input = new Dictionary<string, Dictionary<string, string>>
			{
				{"key1", new Dictionary<string, string> {{"nestedkey1", "nestedvalue1"}}}
			};

			string expected = string.Join(System.Environment.NewLine, new[]
			{
				"new Dictionary<string, Dictionary<string, string>>",
				"{",
				"	{",
				"		\"key1\", new Dictionary<string, string>",
				"		{",
				"			{ \"nestedkey1\", \"nestedvalue1\" }",
				"		}",
				"	}",
				"}"
			});
			AssertExpected(expected, input);
		}

		[Test]
		public void DoubleLayeredDictionaryWithOneItem()
		{
			IDictionary input = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>
			{
				{
					"key1",
					new Dictionary<string, Dictionary<string, string>>
					{
						{
							"nestedkey1",
							new Dictionary<string, string>
							{
								{"nestedkey2", "nestedvalue2"}
							}
						}
					}
				}
			};

			string expected = string.Join(System.Environment.NewLine, new[]
			{
				"new Dictionary<string, Dictionary<string, Dictionary<string, string>>>",
				"{",
				"	{",
				"		\"key1\", new Dictionary<string, Dictionary<string, string>>",
				"		{",
				"			{",
				"				\"nestedkey1\", new Dictionary<string, string>",
				"				{",
				"					{ \"nestedkey2\", \"nestedvalue2\" }",
				"				}",
				"			}",
				"		}",
				"	}",
				"}"
			});
			AssertExpected(expected, input);
		}



		private void AssertExpected(string expected, IDictionary input)
		{
			string actual = input.ToDefinitionWithNewlines();
			string message = $"Expected -----------------\n{expected}\nGot -----------------\n{actual}\n-----------------------\n";
			Assert.AreEqual(expected.Replace("\r\n", "\n"), actual, message);
		}
	}
}
