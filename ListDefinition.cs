
using System.Collections;
using System.Collections.Generic;

namespace JonathonOH.VariableDefinitionStrings
{
	public static class ListDefinition
	{
		public static string ToDefinition(this IList list)
		{
			return $"new {TypeDisplayName.GetTypeName(list.GetType())} {list.GetValueString()}";
		}

		/// <summary>
		/// Returns the contents for a dict in valid C#
		/// For example
		/// { "item1", "item2", "item3" }
		/// </summary>
		public static string GetValueString(this IList list)
		{
			List<string> items = new List<string>();
			foreach (var item in list)
			{
				items.Add(AllDefinitions.ToDefinition(item));
			}
			return $"{{ {string.Join(", ", items)} }}".Replace("  ", " ");
		}
	}
}
