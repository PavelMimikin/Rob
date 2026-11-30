using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct CustomAttributeTypedArgument<TType>
	{
		[CompilerGenerated]
		private readonly TType _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly object _003CValue_003Ek__BackingField;

		public TType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		public object Value
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public CustomAttributeTypedArgument(TType type, [Nullable(2)] object value)
		{
			_003CType_003Ek__BackingField = default(TType);
			_003CValue_003Ek__BackingField = null;
		}
	}
}
