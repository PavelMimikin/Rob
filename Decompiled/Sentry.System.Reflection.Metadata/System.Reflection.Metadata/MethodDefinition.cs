using System.Reflection.Metadata.Ecma335;

namespace System.Reflection.Metadata;

internal readonly struct MethodDefinition
{
	private readonly MetadataReader _reader = null;

	private readonly uint _treatmentAndRowId = 0u;

	private int RowId => 0;

	private MethodDefTreatment Treatment => MethodDefTreatment.None;

	private MethodDefinitionHandle Handle => default;

	public StringHandle Name => default;

	public BlobHandle Signature => default;

	public int RelativeVirtualAddress => 0;

	public MethodAttributes Attributes => MethodAttributes.PrivateScope;

	public MethodImplAttributes ImplAttributes => MethodImplAttributes.IL;

	internal MethodDefinition(MetadataReader reader, uint treatmentAndRowId)
	{
	}

	public MethodSignature<TType> DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
	{
		return default;
	}

	public TypeDefinitionHandle GetDeclaringType()
	{
		return default;
	}

	public ParameterHandleCollection GetParameters()
	{
		return default;
	}

	public GenericParameterHandleCollection GetGenericParameters()
	{
		return default;
	}

	public MethodImport GetImport()
	{
		return default;
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}

	public DeclarativeSecurityAttributeHandleCollection GetDeclarativeSecurityAttributes()
	{
		return default;
	}

	private StringHandle GetProjectedName()
	{
		return default;
	}

	private MethodAttributes GetProjectedFlags()
	{
		return MethodAttributes.PrivateScope;
	}

	private MethodImplAttributes GetProjectedImplFlags()
	{
		return MethodImplAttributes.IL;
	}

	private BlobHandle GetProjectedSignature()
	{
		return default;
	}

	private int GetProjectedRelativeVirtualAddress()
	{
		return 0;
	}
}
