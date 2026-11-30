using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct JsonDerivedType
	{
		[CompilerGenerated]
		private readonly Type _003CDerivedType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly object _003CTypeDiscriminator_003Ek__BackingField;

		public Type DerivedType
		{
			[CompilerGenerated]
			get
			{
				return _003CDerivedType_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		public object TypeDiscriminator
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CTypeDiscriminator_003Ek__BackingField;
			}
		}

		public JsonDerivedType(Type derivedType)
		{
			_003CDerivedType_003Ek__BackingField = null;
			_003CTypeDiscriminator_003Ek__BackingField = null;
		}

		public JsonDerivedType(Type derivedType, int typeDiscriminator)
		{
			_003CDerivedType_003Ek__BackingField = null;
			_003CTypeDiscriminator_003Ek__BackingField = null;
		}

		public JsonDerivedType(Type derivedType, string typeDiscriminator)
		{
			_003CDerivedType_003Ek__BackingField = null;
			_003CTypeDiscriminator_003Ek__BackingField = null;
		}

		internal JsonDerivedType(Type derivedType, object typeDiscriminator)
		{
			_003CDerivedType_003Ek__BackingField = null;
			_003CTypeDiscriminator_003Ek__BackingField = null;
		}

		internal void Deconstruct(out Type derivedType, out object typeDiscriminator)
		{
			derivedType = null;
			typeDiscriminator = null;
		}
	}
}
