using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Diagnostics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class TypeNameHelper
	{
		[NullableContext(0)]
		private struct DisplayNameOptions
		{
			[CompilerGenerated]
			private readonly bool _003CFullName_003Ek__BackingField;

			[CompilerGenerated]
			private readonly bool _003CIncludeGenericParameterNames_003Ek__BackingField;

			public bool FullName
			{
				[IsReadOnly]
				[CompilerGenerated]
				get
				{
					return _003CFullName_003Ek__BackingField;
				}
			}

			public bool IncludeGenericParameterNames
			{
				[IsReadOnly]
				[CompilerGenerated]
				get
				{
					return _003CIncludeGenericParameterNames_003Ek__BackingField;
				}
			}

			public DisplayNameOptions(bool fullName, bool includeGenericParameterNames)
			{
				_003CFullName_003Ek__BackingField = false;
				_003CIncludeGenericParameterNames_003Ek__BackingField = false;
			}
		}

		public static readonly Dictionary<Type, string> BuiltInTypeNames;

		public static readonly Dictionary<string, string> FSharpTypeNames;

		public static string GetTypeDisplayName(Type type, bool fullName = true, bool includeGenericParameterNames = false)
		{
			return null;
		}

		public static StringBuilder AppendTypeDisplayName(this StringBuilder builder, Type type, bool fullName = true, bool includeGenericParameterNames = false)
		{
			return null;
		}

		public static string GetTypeNameForGenericType(Type type)
		{
			return null;
		}

		private static void ProcessType(StringBuilder builder, Type type, DisplayNameOptions options)
		{
		}

		private static void ProcessArrayType(StringBuilder builder, Type type, DisplayNameOptions options)
		{
		}

		private static void ProcessGenericType(StringBuilder builder, Type type, Type[] genericArguments, int length, DisplayNameOptions options)
		{
		}
	}
}
