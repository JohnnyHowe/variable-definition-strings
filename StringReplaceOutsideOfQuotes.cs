namespace JonathonOH.VariableDefinitionStrings
{
	public static class StringReplaceOutsideOfQuotes
	{
		public static string ReplaceOutsideOfQuotes(this string text, string searchTerm, string replacement)
		{
			if (text == null)
			{
				return null;
			}

			if (string.IsNullOrEmpty(searchTerm))
			{
				return text;
			}

			replacement ??= string.Empty;

			bool inSingleQuote = false;
			bool inDoubleQuote = false;
			int index = 0;
			int searchLength = searchTerm.Length;
			System.Text.StringBuilder builder = new System.Text.StringBuilder(text.Length);

			while (index < text.Length)
			{
				char current = text[index];

				if (current == '\'' && !inDoubleQuote)
				{
					inSingleQuote = !inSingleQuote;
					builder.Append(current);
					index++;
					continue;
				}

				if (current == '"' && !inSingleQuote)
				{
					inDoubleQuote = !inDoubleQuote;
					builder.Append(current);
					index++;
					continue;
				}

				if (!inSingleQuote && !inDoubleQuote &&
					index + searchLength <= text.Length &&
					string.CompareOrdinal(text, index, searchTerm, 0, searchLength) == 0)
				{
					builder.Append(replacement);
					index += searchLength;
					continue;
				}

				builder.Append(current);
				index++;
			}

			return builder.ToString();	
		}
	}
}
