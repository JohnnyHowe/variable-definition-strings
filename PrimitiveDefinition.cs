using System;

namespace JonathonOH.VariableDefinitionStrings
{

	public static class PrimitiveDefinition
	{
		public static string ToDefinition(this int value) => value.ToString();
		public static string ToDefinition(this long value) => value.ToString() + "L";
		public static string ToDefinition(this float value) => value.ToString("R") + "f";
		public static string ToDefinition(this double value) => value.ToString("R") + "d";
		public static string ToDefinition(this decimal value) => value.ToString() + "m";
		public static string ToDefinition(this bool value) => value ? "true" : "false";
		public static string ToDefinition(this char value) => $"'{value}'";
		public static string ToDefinition(this string value) => $"\"{value.Replace("\"", "\\\"")}\"";

		public static string ToDefinition(object value)
		{
			if (value is string str) return str.ToDefinition();
			if (value is char ch) return ch.ToDefinition();
			if (value is bool boolean) return boolean.ToDefinition();
			if (value is int intValue) return intValue.ToDefinition();
			if (value is long longValue) return longValue.ToDefinition();
			if (value is float floatValue) return floatValue.ToDefinition();
			if (value is double doubleValue) return doubleValue.ToDefinition();
			if (value is decimal decimalValue) return decimalValue.ToDefinition();

			throw new ArgumentException($"{value.GetType()} is not a primitive!");
		}
	}
}
