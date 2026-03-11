
using System;
using NUnit.Framework;

namespace JonathonOH.VariableDefinitionStrings.Tests
{
	public class TypeDisplayName_GetTypeName_Primitives
	{
		[TestCase(typeof(string), "string")]
		[TestCase(typeof(int), "int")]
		[TestCase(typeof(bool), "bool")]
		[TestCase(typeof(float), "float")]
		[TestCase(typeof(double), "double")]
		[TestCase(typeof(long), "long")]
		[TestCase(typeof(decimal), "decimal")]
		[TestCase(typeof(byte), "byte")]
		[TestCase(typeof(char), "char")]
		[TestCase(typeof(short), "short")]
		[TestCase(typeof(object), "object")]
		public void PrimitiveAliasesAreReturned(Type type, string expected)
		{
			Assert.AreEqual(expected, TypeDisplayName.GetTypeName(type));
		}

		[Test]
		public void UsesAliasForFrameworkTypeAliases()
		{
			Assert.AreEqual("string", TypeDisplayName.GetTypeName(typeof(String)));
			Assert.AreEqual("int", TypeDisplayName.GetTypeName(typeof(Int32)));
			Assert.AreEqual("bool", TypeDisplayName.GetTypeName(typeof(Boolean)));
			Assert.AreEqual("float", TypeDisplayName.GetTypeName(typeof(Single)));
			Assert.AreEqual("double", TypeDisplayName.GetTypeName(typeof(Double)));
			Assert.AreEqual("long", TypeDisplayName.GetTypeName(typeof(Int64)));
			Assert.AreEqual("decimal", TypeDisplayName.GetTypeName(typeof(Decimal)));
			Assert.AreEqual("byte", TypeDisplayName.GetTypeName(typeof(Byte)));
			Assert.AreEqual("char", TypeDisplayName.GetTypeName(typeof(Char)));
			Assert.AreEqual("short", TypeDisplayName.GetTypeName(typeof(Int16)));
			Assert.AreEqual("object", TypeDisplayName.GetTypeName(typeof(Object)));
		}

		[Test]
		public void ReturnsTypeNameForNonMappedTypes()
		{
			Assert.AreEqual("DateTime", TypeDisplayName.GetTypeName(typeof(DateTime)));
		}
	}
}
