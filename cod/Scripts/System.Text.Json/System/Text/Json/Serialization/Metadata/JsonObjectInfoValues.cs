using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class JsonObjectInfoValues<T>
	{
		[CompilerGenerated]
		private readonly JsonNumberHandling _003CNumberHandling_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public Func<T> ObjectCreator
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set;
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1, 1 })]
		public Func<object[], T> ObjectWithParameterizedConstructorCreator
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1, 1 })]
			set;
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1, 1 })]
		public Func<JsonSerializerContext, JsonPropertyInfo[]> PropertyMetadataInitializer
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1, 1 })]
			set;
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1 })]
		public Func<JsonParameterInfoValues[]> ConstructorParameterMetadataInitializer
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1 })]
			set;
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public Func<ICustomAttributeProvider> ConstructorAttributeProviderFactory
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set;
		}

		public JsonNumberHandling NumberHandling
		{
			[CompilerGenerated]
			get
			{
				return _003CNumberHandling_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1 })]
		public Action<Utf8JsonWriter, T> SerializeHandler
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1 })]
			set;
		}
	}
}
