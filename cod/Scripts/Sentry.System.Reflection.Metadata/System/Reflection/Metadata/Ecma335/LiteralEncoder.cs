using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct LiteralEncoder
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

		public LiteralEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		public VectorEncoder Vector()
		{
			return default(VectorEncoder);
		}

		public void TaggedVector(out CustomAttributeArrayTypeEncoder arrayType, out VectorEncoder vector)
		{
			arrayType = default(CustomAttributeArrayTypeEncoder);
			vector = default(VectorEncoder);
		}

		public void TaggedVector(Action<CustomAttributeArrayTypeEncoder> arrayType, Action<VectorEncoder> vector)
		{
		}

		public ScalarEncoder Scalar()
		{
			return default(ScalarEncoder);
		}

		public void TaggedScalar(out CustomAttributeElementTypeEncoder type, out ScalarEncoder scalar)
		{
			type = default(CustomAttributeElementTypeEncoder);
			scalar = default(ScalarEncoder);
		}

		public void TaggedScalar(Action<CustomAttributeElementTypeEncoder> type, Action<ScalarEncoder> scalar)
		{
		}
	}
}
