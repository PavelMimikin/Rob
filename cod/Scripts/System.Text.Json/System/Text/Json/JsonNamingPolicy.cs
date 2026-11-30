using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class JsonNamingPolicy
	{
		[CompilerGenerated]
		private static readonly JsonNamingPolicy _003CCamelCase_003Ek__BackingField;

		private static readonly JsonNamingPolicy SnakeCaseLower;

		private static readonly JsonNamingPolicy SnakeCaseUpper;

		private static readonly JsonNamingPolicy KebabCaseLower;

		private static readonly JsonNamingPolicy KebabCaseUpper;

		public static JsonNamingPolicy CamelCase
		{
			[CompilerGenerated]
			get
			{
				return _003CCamelCase_003Ek__BackingField;
			}
		}

		public abstract string ConvertName(string name);
	}
}
