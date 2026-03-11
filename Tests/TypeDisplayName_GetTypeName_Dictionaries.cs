
using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace JonathonOH.VariableDefinitionStrings.Tests
{
	public class TypeDisplayName_GetTypeString_Dictionaries_Tests
	{
		[Test]
		public void StringKey_StringValue()
		{
			Type type = typeof(Dictionary<string, string>);
			Assert.AreEqual("Dictionary<string, string>", TypeDisplayName.GetTypeName(type));
		}

		[Test]
		public void StringKey_StringStringDictionaryValue()
		{
			Type type = typeof(Dictionary<string, Dictionary<string, string>>);
			Assert.AreEqual("Dictionary<string, Dictionary<string, string>>", TypeDisplayName.GetTypeName(type));
		}
	}
}
