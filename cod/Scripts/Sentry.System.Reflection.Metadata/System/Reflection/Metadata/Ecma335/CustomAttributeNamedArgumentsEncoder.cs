using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct CustomAttributeNamedArgumentsEncoder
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

		public CustomAttributeNamedArgumentsEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		public NamedArgumentsEncoder Count(int count)
		{
			return default(NamedArgumentsEncoder);
		}
	}
}
