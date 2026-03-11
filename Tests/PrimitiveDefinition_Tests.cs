using System;
using System.Globalization;
using NUnit.Framework;

namespace JonathonOH.VariableDefinitionStrings.Tests
{
	public class PrimitiveDefinition_Tests
	{
		[Test]
		public void Int_ToDefinition()
		{
			AssertInvariant("42", () => 42.ToDefinition());
		}

		[Test]
		public void Long_ToDefinition()
		{
			AssertInvariant("42L", () => 42L.ToDefinition());
		}

		[Test]
		public void Float_ToDefinition()
		{
			AssertInvariant("1.25f", () => 1.25f.ToDefinition());
		}

		[Test]
		public void Double_ToDefinition()
		{
			AssertInvariant("1.25d", () => 1.25d.ToDefinition());
		}

		[Test]
		public void Decimal_ToDefinition()
		{
			AssertInvariant("1.25m", () => 1.25m.ToDefinition());
		}

		[Test]
		public void Bool_ToDefinition()
		{
			Assert.AreEqual("true", true.ToDefinition());
			Assert.AreEqual("false", false.ToDefinition());
		}

		[Test]
		public void Char_ToDefinition()
		{
			Assert.AreEqual("'a'", 'a'.ToDefinition());
		}

		[Test]
		public void String_ToDefinition_EscapesQuotes()
		{
			Assert.AreEqual("\"a\\\"b\"", "a\"b".ToDefinition());
		}

		private static void AssertInvariant(string expected, Func<string> actualProvider)
		{
			CultureInfo originalCulture = CultureInfo.CurrentCulture;
			CultureInfo originalUiCulture = CultureInfo.CurrentUICulture;
			try
			{
				CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
				CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
				Assert.AreEqual(expected, actualProvider());
			}
			finally
			{
				CultureInfo.CurrentCulture = originalCulture;
				CultureInfo.CurrentUICulture = originalUiCulture;
			}
		}
	}
}
