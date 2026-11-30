using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct CustomAttribute
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly uint _treatmentAndRowId;

		private int RowId
		{
			get
			{
				return 0;
			}
		}

		private CustomAttributeHandle Handle
		{
			get
			{
				return default(CustomAttributeHandle);
			}
		}

		private MethodDefTreatment Treatment
		{
			get
			{
				return MethodDefTreatment.None;
			}
		}

		public EntityHandle Constructor
		{
			get
			{
				return default(EntityHandle);
			}
		}

		public EntityHandle Parent
		{
			get
			{
				return default(EntityHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle Value
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		internal CustomAttribute(System.Reflection.Metadata.MetadataReader reader, uint treatmentAndRowId)
		{
			_reader = null;
			_treatmentAndRowId = 0u;
		}

		public CustomAttributeValue<TType> DecodeValue<TType>(ICustomAttributeTypeProvider<TType> provider)
		{
			return default(CustomAttributeValue<TType>);
		}

		private System.Reflection.Metadata.BlobHandle GetProjectedValue()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		private System.Reflection.Metadata.BlobHandle GetProjectedValue(CustomAttributeValueTreatment treatment)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		private static AttributeTargets ProjectAttributeTargetValue(uint rawValue)
		{
			return (AttributeTargets)0;
		}
	}
}
