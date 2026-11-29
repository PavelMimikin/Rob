using System.Reflection.Metadata.Ecma335;

namespace System.Reflection.Metadata;

internal readonly struct TypeReference
{
	private readonly MetadataReader _reader = null;

	private readonly uint _treatmentAndRowId = 0u;

	private int RowId => 0;

	private TypeRefTreatment Treatment => TypeRefTreatment.None;

	private TypeReferenceHandle Handle => default;

	public EntityHandle ResolutionScope => default;

	public StringHandle Name => default;

	public StringHandle Namespace => default;

	internal TypeRefSignatureTreatment SignatureTreatment => TypeRefSignatureTreatment.None;

	internal TypeReference(MetadataReader reader, uint treatmentAndRowId)
	{
	}

	private EntityHandle GetProjectedResolutionScope()
	{
		return default;
	}

	private StringHandle GetProjectedName()
	{
		return default;
	}

	private StringHandle GetProjectedNamespace()
	{
		return default;
	}

	private TypeRefSignatureTreatment GetProjectedSignatureTreatment()
	{
		return TypeRefSignatureTreatment.None;
	}
}
