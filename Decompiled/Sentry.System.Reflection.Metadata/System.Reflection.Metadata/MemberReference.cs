using System.Reflection.Metadata.Ecma335;

namespace System.Reflection.Metadata;

internal readonly struct MemberReference
{
	private readonly MetadataReader _reader = null;

	private readonly uint _treatmentAndRowId = 0u;

	private int RowId => 0;

	private MemberRefTreatment Treatment => MemberRefTreatment.None;

	private MemberReferenceHandle Handle => default;

	public EntityHandle Parent => default;

	public StringHandle Name => default;

	public BlobHandle Signature => default;

	internal MemberReference(MetadataReader reader, uint treatmentAndRowId)
	{
	}

	public TType DecodeFieldSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
	{
		return default;
	}

	public MethodSignature<TType> DecodeMethodSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
	{
		return default;
	}

	public MemberReferenceKind GetKind()
	{
		return MemberReferenceKind.Method;
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}

	private EntityHandle GetProjectedParent()
	{
		return default;
	}

	private StringHandle GetProjectedName()
	{
		return default;
	}

	private BlobHandle GetProjectedSignature()
	{
		return default;
	}
}
