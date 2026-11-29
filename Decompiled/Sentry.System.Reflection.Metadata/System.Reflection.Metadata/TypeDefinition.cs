using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;

namespace System.Reflection.Metadata;

internal readonly struct TypeDefinition
{
	private readonly MetadataReader _reader = null;

	private readonly uint _treatmentAndRowId = 0u;

	private int RowId => 0;

	private TypeDefTreatment Treatment => TypeDefTreatment.None;

	private TypeDefinitionHandle Handle => default;

	public TypeAttributes Attributes => TypeAttributes.NotPublic;

	public bool IsNested => false;

	public StringHandle Name => default;

	public StringHandle Namespace => default;

	public NamespaceDefinitionHandle NamespaceDefinition => default;

	public EntityHandle BaseType => default;

	internal TypeDefinition(MetadataReader reader, uint treatmentAndRowId)
	{
	}

	public TypeLayout GetLayout()
	{
		return default;
	}

	public TypeDefinitionHandle GetDeclaringType()
	{
		return default;
	}

	public GenericParameterHandleCollection GetGenericParameters()
	{
		return default;
	}

	public MethodDefinitionHandleCollection GetMethods()
	{
		return default;
	}

	public FieldDefinitionHandleCollection GetFields()
	{
		return default;
	}

	public PropertyDefinitionHandleCollection GetProperties()
	{
		return default;
	}

	public EventDefinitionHandleCollection GetEvents()
	{
		return default;
	}

	public ImmutableArray<TypeDefinitionHandle> GetNestedTypes()
	{
		return default;
	}

	public MethodImplementationHandleCollection GetMethodImplementations()
	{
		return default;
	}

	public InterfaceImplementationHandleCollection GetInterfaceImplementations()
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

	private TypeAttributes GetProjectedFlags()
	{
		return TypeAttributes.NotPublic;
	}

	private StringHandle GetProjectedName()
	{
		return default;
	}

	private NamespaceDefinitionHandle GetProjectedNamespace()
	{
		return default;
	}

	private StringHandle GetProjectedNamespaceString()
	{
		return default;
	}

	private EntityHandle GetProjectedBaseType()
	{
		return default;
	}
}
