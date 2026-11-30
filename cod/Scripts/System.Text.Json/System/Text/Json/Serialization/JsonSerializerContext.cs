using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization
{
	public abstract class JsonSerializerContext : IJsonTypeInfoResolver, IBuiltInJsonTypeInfoResolver
	{
		private JsonSerializerOptions _options;

		[System.Runtime.CompilerServices.Nullable(1)]
		public JsonSerializerOptions Options
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		protected abstract JsonSerializerOptions GeneratedSerializerOptions
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get;
		}

		internal void AssociateWithOptions(JsonSerializerOptions options)
		{
		}

		bool IBuiltInJsonTypeInfoResolver.IsCompatibleWithOptions(JsonSerializerOptions options)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		protected JsonSerializerContext(JsonSerializerOptions options)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public abstract JsonTypeInfo GetTypeInfo(Type type);

		JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
		{
			return null;
		}
	}
}
