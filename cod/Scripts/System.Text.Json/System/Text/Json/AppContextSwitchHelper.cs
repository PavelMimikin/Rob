using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	internal static class AppContextSwitchHelper
	{
		[CompilerGenerated]
		private static readonly bool _003CIsSourceGenReflectionFallbackEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly bool _003CRespectNullableAnnotationsDefault_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly bool _003CRespectRequiredConstructorParametersDefault_003Ek__BackingField;

		public static bool IsSourceGenReflectionFallbackEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSourceGenReflectionFallbackEnabled_003Ek__BackingField;
			}
		}

		public static bool RespectNullableAnnotationsDefault
		{
			[CompilerGenerated]
			get
			{
				return _003CRespectNullableAnnotationsDefault_003Ek__BackingField;
			}
		}

		public static bool RespectRequiredConstructorParametersDefault
		{
			[CompilerGenerated]
			get
			{
				return _003CRespectRequiredConstructorParametersDefault_003Ek__BackingField;
			}
		}
	}
}
