using System;
using System.Collections;

namespace JonathonOH.VariableDefinitionStrings
{
	public static class AllDefinitions
	{
		public static string ToDefinition(object value)
		{
			if (value == null) return "null";

			try
			{
				return PrimitiveDefinition.ToDefinition(value);
			}
			catch (ArgumentException) { }

			if (value is IDictionary dict) return dict.ToDefinition();
			if (value is IList list) return list.ToDefinition();

			return value.ToString();
		}
	}
}
