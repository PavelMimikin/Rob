using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class JsonPropertyInfoValues<T>
	{
		public bool IsProperty { get; set; }

		public bool IsPublic { get; set; }

		public bool IsVirtual { get; set; }

		public Type DeclaringType { get; set; }

		public JsonTypeInfo PropertyTypeInfo { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		public JsonConverter<T> Converter
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1, 2 })]
		public Func<object, T> Getter
		{
			get; [param: Nullable(new byte[] { 2, 1, 2 })]
			set;
		}

		[Nullable(new byte[] { 2, 1, 2 })]
		public Action<object, T> Setter
		{
			get; [param: Nullable(new byte[] { 2, 1, 2 })]
			set;
		}

		public JsonIgnoreCondition? IgnoreCondition { get; set; }

		public bool HasJsonInclude { get; set; }

		public bool IsExtensionData { get; set; }

		public JsonNumberHandling? NumberHandling { get; set; }

		public string PropertyName { get; set; }

		[Nullable(2)]
		public string JsonPropertyName
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}
	}
}
