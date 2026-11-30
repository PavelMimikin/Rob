using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class JsonCollectionInfoValues<TCollection>
	{
		[CompilerGenerated]
		private readonly JsonTypeInfo _003CKeyInfo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonTypeInfo _003CElementInfo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonNumberHandling _003CNumberHandling_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public Func<TCollection> ObjectCreator
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set;
		}

		public JsonTypeInfo KeyInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CKeyInfo_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		public JsonTypeInfo ElementInfo
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CElementInfo_003Ek__BackingField;
			}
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
		public Action<Utf8JsonWriter, TCollection> SerializeHandler
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1 })]
			set;
		}
	}
}
