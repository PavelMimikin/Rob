using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class JsonObjectInfoValues<T>
	{
		[Nullable(new byte[] { 2, 1 })]
		public Func<T> ObjectCreator
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1, 1, 1 })]
		public Func<object[], T> ObjectWithParameterizedConstructorCreator
		{
			get; [param: Nullable(new byte[] { 2, 1, 1, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1, 1, 1 })]
		public Func<JsonSerializerContext, JsonPropertyInfo[]> PropertyMetadataInitializer
		{
			get; [param: Nullable(new byte[] { 2, 1, 1, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		public Func<JsonParameterInfoValues[]> ConstructorParameterMetadataInitializer
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			set;
		}

		public JsonNumberHandling NumberHandling { get; set; }

		[Nullable(new byte[] { 2, 1, 1 })]
		public Action<Utf8JsonWriter, T> SerializeHandler
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			set;
		}
	}
}
