using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public static class JsonTypeInfoResolver
	{
		[CompilerGenerated]
		private static readonly IJsonTypeInfoResolver _003CEmpty_003Ek__BackingField;

		internal static IJsonTypeInfoResolver Empty
		{
			[CompilerGenerated]
			get
			{
				return _003CEmpty_003Ek__BackingField;
			}
		}

		public static IJsonTypeInfoResolver Combine([ParamCollection][ScopedRef][System.Runtime.CompilerServices.Nullable(new byte[] { 0, 2 })] ReadOnlySpan<IJsonTypeInfoResolver> resolvers)
		{
			return null;
		}

		internal static bool IsCompatibleWithOptions(this IJsonTypeInfoResolver resolver, JsonSerializerOptions options)
		{
			return false;
		}
	}
}
