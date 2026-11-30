using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct LiteralsEncoder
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

		public LiteralsEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		public LiteralEncoder AddLiteral()
		{
			return default(LiteralEncoder);
		}
	}
}
