using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ImportDefinition
	{
		[CompilerGenerated]
		private readonly ImportDefinitionKind _003CKind_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.Metadata.BlobHandle _003CAlias_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AssemblyReferenceHandle _003CTargetAssembly_003Ek__BackingField;

		private readonly System.Reflection.Metadata.Handle _typeOrNamespace;

		public ImportDefinitionKind Kind
		{
			[CompilerGenerated]
			get
			{
				return _003CKind_003Ek__BackingField;
			}
		}

		public System.Reflection.Metadata.BlobHandle Alias
		{
			[CompilerGenerated]
			get
			{
				return _003CAlias_003Ek__BackingField;
			}
		}

		public AssemblyReferenceHandle TargetAssembly
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetAssembly_003Ek__BackingField;
			}
		}

		public System.Reflection.Metadata.BlobHandle TargetNamespace
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		public EntityHandle TargetType
		{
			get
			{
				return default(EntityHandle);
			}
		}

		internal ImportDefinition(ImportDefinitionKind kind, System.Reflection.Metadata.BlobHandle alias = default(System.Reflection.Metadata.BlobHandle), AssemblyReferenceHandle assembly = default(AssemblyReferenceHandle), System.Reflection.Metadata.Handle typeOrNamespace = default(System.Reflection.Metadata.Handle))
		{
			_003CKind_003Ek__BackingField = (ImportDefinitionKind)0;
			_003CAlias_003Ek__BackingField = default(System.Reflection.Metadata.BlobHandle);
			_003CTargetAssembly_003Ek__BackingField = default(AssemblyReferenceHandle);
			_typeOrNamespace = default(System.Reflection.Metadata.Handle);
		}
	}
}
