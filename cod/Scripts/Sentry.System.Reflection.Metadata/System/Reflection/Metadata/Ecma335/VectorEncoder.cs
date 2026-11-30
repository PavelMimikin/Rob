using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct VectorEncoder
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

		public VectorEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		public LiteralsEncoder Count(int count)
		{
			return default(LiteralsEncoder);
		}
	}
}
