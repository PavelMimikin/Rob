using System.Reflection.Metadata.Ecma335;

namespace System.Reflection.Metadata;

internal readonly struct FieldDefinition
{
	private readonly MetadataReader _reader = null;

	private readonly uint _treatmentAndRowId = 0u;

	private int RowId => 0;

	private FieldDefTreatment Treatment => FieldDefTreatment.None;

	private FieldDefinitionHandle Handle => default;

	public StringHandle Name => default;

	public FieldAttributes Attributes => FieldAttributes.PrivateScope;

	public BlobHandle Signature => default;

	internal FieldDefinition(MetadataReader reader, uint treatmentAndRowId)
	{
	}

	public TType DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
	{
		return default;
	}

	public TypeDefinitionHandle GetDeclaringType()
	{
		return default;
	}

	public ConstantHandle GetDefaultValue()
	{
		return default;
	}

	public int GetRelativeVirtualAddress()
	{
		return 0;
	}

	public int GetOffset()
	{
		return 0;
	}

	public BlobHandle GetMarshallingDescriptor()
	{
		return default;
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}

	private StringHandle GetProjectedName()
	{
		return default;
	}

	private FieldAttributes GetProjectedFlags()
	{
		return FieldAttributes.PrivateScope;
	}

	private BlobHandle GetProjectedSignature()
	{
		return default;
	}
}
