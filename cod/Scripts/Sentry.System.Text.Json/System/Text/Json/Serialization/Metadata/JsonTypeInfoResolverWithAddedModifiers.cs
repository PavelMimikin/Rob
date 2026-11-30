namespace System.Text.Json.Serialization.Metadata
{
	internal sealed class JsonTypeInfoResolverWithAddedModifiers : IJsonTypeInfoResolver
	{
		private readonly IJsonTypeInfoResolver _source;

		private readonly Action<JsonTypeInfo>[] _modifiers;

		public JsonTypeInfoResolverWithAddedModifiers(IJsonTypeInfoResolver source, Action<JsonTypeInfo>[] modifiers)
		{
		}

		public JsonTypeInfoResolverWithAddedModifiers WithAddedModifier(Action<JsonTypeInfo> modifier)
		{
			return null;
		}

		public JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options)
		{
			return null;
		}
	}
}
