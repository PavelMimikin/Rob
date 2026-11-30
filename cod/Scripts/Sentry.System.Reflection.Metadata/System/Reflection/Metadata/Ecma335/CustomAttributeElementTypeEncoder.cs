using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct CustomAttributeElementTypeEncoder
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

		public CustomAttributeElementTypeEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		private void WriteTypeCode(SerializationTypeCode value)
		{
		}

		public void Boolean()
		{
		}

		public void Char()
		{
		}

		public void SByte()
		{
		}

		public void Byte()
		{
		}

		public void Int16()
		{
		}

		public void UInt16()
		{
		}

		public void Int32()
		{
		}

		public void UInt32()
		{
		}

		public void Int64()
		{
		}

		public void UInt64()
		{
		}

		public void Single()
		{
		}

		public void Double()
		{
		}

		public void String()
		{
		}

		public void PrimitiveType(PrimitiveSerializationTypeCode type)
		{
		}

		public void SystemType()
		{
		}

		public void Enum(string enumTypeName)
		{
		}
	}
}
