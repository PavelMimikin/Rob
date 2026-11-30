using System.Collections.Generic;

namespace System.Text.Json.Serialization.Metadata
{
	internal class JsonTypeInfoResolverChain : ConfigurationList<IJsonTypeInfoResolver>, IJsonTypeInfoResolver, IBuiltInJsonTypeInfoResolver
	{
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public JsonTypeInfoResolverChain()
			: base((IEnumerable<IJsonTypeInfoResolver>)null)
		{
		}

		protected override void OnCollectionModifying()
		{
		}

		public JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options)
		{
			return null;
		}

		internal void AddFlattened(IJsonTypeInfoResolver resolver)
		{
		}

		bool IBuiltInJsonTypeInfoResolver.IsCompatibleWithOptions(JsonSerializerOptions options)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
