
using System;
using System.Collections.Generic;

namespace JonathonOH.VariableDefinitionStrings
{
	public static class TypeDisplayName
	{
		public static string GetTypeName(Type type)
		{
			if (type == typeof(string)) return "string";
			if (type == typeof(int)) return "int";
			if (type == typeof(bool)) return "bool";
			if (type == typeof(float)) return "float";
			if (type == typeof(double)) return "double";
			if (type == typeof(long)) return "long";
			if (type == typeof(decimal)) return "decimal";
			if (type == typeof(byte)) return "byte";
			if (type == typeof(char)) return "char";
			if (type == typeof(short)) return "short";
			if (type == typeof(object)) return "object";

			// Handle Dictionary<,>
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>))
			{
				Type keyType = type.GetGenericArguments()[0];
				Type valueType = type.GetGenericArguments()[1];
				return $"Dictionary<{GetTypeName(keyType)}, {GetTypeName(valueType)}>";
			}

			// Handle List<T>
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
			{
				Type elemType = type.GetGenericArguments()[0];
				return $"List<{GetTypeName(elemType)}>";
			}

			// Handle arrays
			if (type.IsArray)
			{
				Type elemType = type.GetElementType()!;
				return $"{GetTypeName(elemType)}[]";
			}

			// Generic fallback
			if (type.IsGenericType)
			{
				var genericArgs = string.Join(", ", Array.ConvertAll(type.GetGenericArguments(), GetTypeName));
				return $"{type.Name.Split('`')[0]}<{genericArgs}>";
			}


			return type.Name;
		}

		public static string GetTypeName()
		{
			return "";
		}
	}
}
