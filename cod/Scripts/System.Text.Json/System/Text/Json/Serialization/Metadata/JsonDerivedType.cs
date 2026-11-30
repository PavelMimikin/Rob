using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[IsReadOnly]
	public struct JsonDerivedType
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

		[System.Runtime.CompilerServices.Nullable(2)]
		public object TypeDiscriminator
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CTypeDiscriminator_003Ek__BackingField;
			}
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
