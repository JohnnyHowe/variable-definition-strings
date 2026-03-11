
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using UnityEngine;

namespace JonathonOH.VariableDefinitionStrings
{
	public static class DictionaryDefinition
	{
		public static string ToDefinitionWithNewlines(this IDictionary dict)
		{
			return $"new {TypeDisplayName.GetTypeName(dict.GetType())}{dict.GetFormattedValueString()}";
		}

		public static string ToDefinition(this IDictionary dict)
		{
			return $"new {TypeDisplayName.GetTypeName(dict.GetType())} {dict.GetValueString()}";
		}

		public static string GetFormattedValueStringOld(this IDictionary dict, string indentChar)
		{
			if (dict.Keys.Count == 0) return " { }";

			string singleLineContents = dict.GetValueString();

			// split by brackets
			List<string> lines = SplitValueStringIntoNewlines(singleLineContents);

			// indent
			List<string> indentedLines = new List<string>();
			int indentLevel = 0;
			foreach (string line in lines)
			{
				if (line == "}") indentLevel -= 1;
				indentedLines.Add(Repeat(indentChar, Mathf.Max(0, indentLevel)) + line);
				if (line == "{") indentLevel += 1;
			}

			return "\n" + string.Join("\n", indentedLines);
		}

		private static List<string> SplitValueStringIntoNewlines(string input)
		{
			string withNewlinesInserted = input;
			withNewlinesInserted = withNewlinesInserted.ReplaceOutsideOfQuotes("{ {", "{\n{");
			withNewlinesInserted = withNewlinesInserted.ReplaceOutsideOfQuotes("} }", "}\n}");
			withNewlinesInserted = withNewlinesInserted.ReplaceOutsideOfQuotes("}, {", "},\n{");
			// withNewlinesInserted = withNewlinesInserted.ReplaceOutsideOfQuotes(",", ",\n");
			return withNewlinesInserted
				.Split('\n')
				.Select(line => line.Trim())
				.Where(line => line != string.Empty)
				.ToList();
		}

		public static string GetFormattedValueString(this IDictionary dict)
		{
			if (dict.Keys.Count == 0) return " { }";

			List<string> items = new List<string>();
			foreach (DictionaryEntry entry in dict)
			{
				string keyStr = AllDefinitions.ToDefinition(entry.Key);

				if (entry.Value is IDictionary entryDict && entryDict.Keys.Count > 0)
				{
					items.Add($"{{\n{keyStr}, {entryDict.ToDefinitionWithNewlines()}\n}}");
				}
				else
				{
					items.Add($"{{ {keyStr}, {AllDefinitions.ToDefinition(entry.Value)} }}");
				}
			}

			string flat = $"\n{{\n{string.Join($",\n", items)}\n}}".Replace("  ", " ");
			string[] lines = flat.Split('\n');

			int indentLevel = 0;
			for (int i = 0; i < lines.Length; i++)
			{
				string line = lines[i].Trim();

				if (line == "}") indentLevel--;

				string indented = Repeat("\t", Mathf.Max(0, indentLevel)) + line;

				if (line == "{") indentLevel++;

				lines[i] = indented;
			}

			return string.Join("\n", lines);
		}

		private static string Repeat(string text, int n)
		{
			return string.Concat(Enumerable.Repeat(text, n));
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
