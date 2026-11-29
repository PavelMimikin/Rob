using System.Reflection.Metadata.Ecma335;

namespace System.Reflection.Metadata;

internal readonly struct CustomAttribute
{
	private readonly MetadataReader _reader = null;

	private readonly uint _treatmentAndRowId = 0u;

	private int RowId => 0;

	private CustomAttributeHandle Handle => default;

	private MethodDefTreatment Treatment => MethodDefTreatment.None;

	public EntityHandle Constructor => default;

	public EntityHandle Parent => default;

	public BlobHandle Value => default;

	internal CustomAttribute(MetadataReader reader, uint treatmentAndRowId)
	{
	}

	public CustomAttributeValue<TType> DecodeValue<TType>(ICustomAttributeTypeProvider<TType> provider) where TType : notnull
	{
		return default;
	}

	private BlobHandle GetProjectedValue()
	{
		return default;
	}

	private BlobHandle GetProjectedValue(CustomAttributeValueTreatment treatment)
	{
		return default;
	}

	private static AttributeTargets ProjectAttributeTargetValue(uint rawValue)
	{
		return (AttributeTargets)0;
	}
}
