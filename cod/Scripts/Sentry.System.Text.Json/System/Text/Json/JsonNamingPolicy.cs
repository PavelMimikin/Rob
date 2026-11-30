using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class JsonNamingPolicy
	{
		[CompilerGenerated]
		private static readonly JsonNamingPolicy _003CCamelCase_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly JsonNamingPolicy _003CSnakeCaseLower_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly JsonNamingPolicy _003CSnakeCaseUpper_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly JsonNamingPolicy _003CKebabCaseLower_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly JsonNamingPolicy _003CKebabCaseUpper_003Ek__BackingField;

		public static JsonNamingPolicy CamelCase
		{
			[CompilerGenerated]
			get
			{
				return _003CCamelCase_003Ek__BackingField;
			}
		}

		public static JsonNamingPolicy SnakeCaseLower
		{
			[CompilerGenerated]
			get
			{
				return _003CSnakeCaseLower_003Ek__BackingField;
			}
		}

		public static JsonNamingPolicy SnakeCaseUpper
		{
			[CompilerGenerated]
			get
			{
				return _003CSnakeCaseUpper_003Ek__BackingField;
			}
		}

		public static JsonNamingPolicy KebabCaseLower
		{
			[CompilerGenerated]
			get
			{
				return _003CKebabCaseLower_003Ek__BackingField;
			}
		}

		public static JsonNamingPolicy KebabCaseUpper
		{
			[CompilerGenerated]
			get
			{
				return _003CKebabCaseUpper_003Ek__BackingField;
			}
		}

		public abstract string ConvertName(string name);
	}
}
