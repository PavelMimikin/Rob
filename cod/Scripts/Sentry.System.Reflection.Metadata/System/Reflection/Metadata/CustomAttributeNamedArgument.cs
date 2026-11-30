using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(2)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct CustomAttributeNamedArgument<TType>
	{
		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomAttributeNamedArgumentKind _003CKind_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TType _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly object _003CValue_003Ek__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public CustomAttributeNamedArgumentKind Kind
		{
			[CompilerGenerated]
			get
			{
				return _003CKind_003Ek__BackingField;
			}
		}

		[Nullable(1)]
		public TType Type
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public object Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public CustomAttributeNamedArgument(string name, CustomAttributeNamedArgumentKind kind, [Nullable(1)] TType type, object value)
		{
			_003CName_003Ek__BackingField = null;
			_003CKind_003Ek__BackingField = (CustomAttributeNamedArgumentKind)0;
			_003CType_003Ek__BackingField = default(TType);
			_003CValue_003Ek__BackingField = null;
		}
	}
}
