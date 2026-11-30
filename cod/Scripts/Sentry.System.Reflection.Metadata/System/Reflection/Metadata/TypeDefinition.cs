using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct TypeDefinition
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

		private TypeDefTreatment Treatment
		{
			get
			{
				return TypeDefTreatment.None;
			}
		}

		private TypeDefinitionHandle Handle
		{
			get
			{
				return default(TypeDefinitionHandle);
			}
		}

		public TypeAttributes Attributes
		{
			get
			{
				return TypeAttributes.NotPublic;
			}
		}

		public bool IsNested
		{
			get
			{
				return false;
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public StringHandle Namespace
		{
			get
			{
				return default(StringHandle);
			}
		}

		public NamespaceDefinitionHandle NamespaceDefinition
		{
			get
			{
				return default(NamespaceDefinitionHandle);
			}
		}

		public EntityHandle BaseType
		{
			get
			{
				return default(EntityHandle);
			}
		}

		[NullableContext(1)]
		internal TypeDefinition(System.Reflection.Metadata.MetadataReader reader, uint treatmentAndRowId)
		{
			_reader = null;
			_treatmentAndRowId = 0u;
		}

		public TypeLayout GetLayout()
		{
			return default(TypeLayout);
		}

		public TypeDefinitionHandle GetDeclaringType()
		{
			return default(TypeDefinitionHandle);
		}

		public GenericParameterHandleCollection GetGenericParameters()
		{
			return default(GenericParameterHandleCollection);
		}

		public MethodDefinitionHandleCollection GetMethods()
		{
			return default(MethodDefinitionHandleCollection);
		}

		public FieldDefinitionHandleCollection GetFields()
		{
			return default(FieldDefinitionHandleCollection);
		}

		public PropertyDefinitionHandleCollection GetProperties()
		{
			return default(PropertyDefinitionHandleCollection);
		}

		public EventDefinitionHandleCollection GetEvents()
		{
			return default(EventDefinitionHandleCollection);
		}

		public System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle> GetNestedTypes()
		{
			return default(System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle>);
		}

		public MethodImplementationHandleCollection GetMethodImplementations()
		{
			return default(MethodImplementationHandleCollection);
		}

		public InterfaceImplementationHandleCollection GetInterfaceImplementations()
		{
			return default(InterfaceImplementationHandleCollection);
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}

		public DeclarativeSecurityAttributeHandleCollection GetDeclarativeSecurityAttributes()
		{
			return default(DeclarativeSecurityAttributeHandleCollection);
		}

		private TypeAttributes GetProjectedFlags()
		{
			return TypeAttributes.NotPublic;
		}

		private StringHandle GetProjectedName()
		{
			return default(StringHandle);
		}

		private NamespaceDefinitionHandle GetProjectedNamespace()
		{
			return default(NamespaceDefinitionHandle);
		}

		private StringHandle GetProjectedNamespaceString()
		{
			return default(StringHandle);
		}

		private EntityHandle GetProjectedBaseType()
		{
			return default(EntityHandle);
		}
	}
}
