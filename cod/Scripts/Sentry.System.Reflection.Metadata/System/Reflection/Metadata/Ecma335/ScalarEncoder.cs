using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct ScalarEncoder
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

		public ScalarEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		public void NullArray()
		{
		}

		[NullableContext(2)]
		public void Constant(object value)
		{
		}

		[NullableContext(2)]
		public void SystemType(string serializedTypeName)
		{
		}

		private void String(string value)
		{
		}
	}
}
