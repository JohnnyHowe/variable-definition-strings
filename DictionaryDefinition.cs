
using System.Collections;
using System.Collections.Generic;

namespace JonathonOH.VariableDefinitionStrings
{
	public static class DictionaryDefinition
	{
		public static string ToDefinition(this IDictionary dict)
		{
			return $"new {TypeDisplayName.GetTypeName(dict.GetType())} {dict.GetValueString()}";
		}

		/// <summary>
		/// Returns the contents for a dict in valid C#
		/// For example
		/// { { "value1", 1234 }, { "value2", 0 } }
		/// </summary>
		public static string GetValueString(this IDictionary dict)
		{
			List<string> items = new List<string>();
			foreach (DictionaryEntry entry in dict)
			{
				string keyStr = AllDefinitions.ToDefinition(entry.Key);
				string valueStr = AllDefinitions.ToDefinition(entry.Value);

				items.Add($"{{ {keyStr}, {valueStr} }}");
			}

			return $"{{ {string.Join(", ", items)} }}".Replace("  ", " ");
		}
	}
}
