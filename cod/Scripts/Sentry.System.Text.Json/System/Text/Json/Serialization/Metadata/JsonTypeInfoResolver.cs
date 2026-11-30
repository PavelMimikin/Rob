using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class JsonTypeInfoResolver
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

		public static IJsonTypeInfoResolver Combine([Nullable(new byte[] { 1, 2 })] params IJsonTypeInfoResolver[] resolvers)
		{
			return null;
		}

		public static IJsonTypeInfoResolver WithAddedModifier(this IJsonTypeInfoResolver resolver, Action<JsonTypeInfo> modifier)
		{
			return null;
		}

		internal static bool IsCompatibleWithOptions(this IJsonTypeInfoResolver resolver, JsonSerializerOptions options)
		{
			return false;
		}
	}
}
