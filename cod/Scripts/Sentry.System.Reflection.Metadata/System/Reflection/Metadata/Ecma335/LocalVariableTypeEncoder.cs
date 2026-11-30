using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct LocalVariableTypeEncoder
	{
		[CompilerGenerated]
		private readonly BlobBuilder _003CBuilder_003Ek__BackingField;

		public BlobBuilder Builder
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilder_003Ek__BackingField;
			}
		}

		public LocalVariableTypeEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		public CustomModifiersEncoder CustomModifiers()
		{
			return default(CustomModifiersEncoder);
		}

		public SignatureTypeEncoder Type(bool isByRef = false, bool isPinned = false)
		{
			return default(SignatureTypeEncoder);
		}

		public void TypedReference()
		{
		}
	}
}
