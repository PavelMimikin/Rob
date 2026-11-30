using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization
{
	internal abstract class JsonSerializerContext : IJsonTypeInfoResolver, IBuiltInJsonTypeInfoResolver
	{
		private JsonSerializerOptions _options;

		[Nullable(1)]
		public JsonSerializerOptions Options
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		protected abstract JsonSerializerOptions GeneratedSerializerOptions
		{
			[NullableContext(2)]
			get;
		}

		internal void AssociateWithOptions(JsonSerializerOptions options)
		{
		}

		bool IBuiltInJsonTypeInfoResolver.IsCompatibleWithOptions(JsonSerializerOptions options)
		{
			return false;
		}

		[NullableContext(2)]
		protected JsonSerializerContext(JsonSerializerOptions options)
		{
		}

		[NullableContext(1)]
		public abstract JsonTypeInfo GetTypeInfo(Type type);

		JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
		{
			return null;
		}
	}
}
