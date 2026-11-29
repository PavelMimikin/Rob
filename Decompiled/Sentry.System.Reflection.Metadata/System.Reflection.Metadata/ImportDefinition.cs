namespace System.Reflection.Metadata;

internal readonly struct ImportDefinition
{
	private readonly Handle _typeOrNamespace = default;

	public ImportDefinitionKind Kind { get; } = (ImportDefinitionKind)0;

	public BlobHandle Alias { get; } = default;

	public AssemblyReferenceHandle TargetAssembly { get; } = default;

	public BlobHandle TargetNamespace => default;

	public EntityHandle TargetType => default;

	internal ImportDefinition(ImportDefinitionKind kind, BlobHandle alias = default(BlobHandle), AssemblyReferenceHandle assembly = default(AssemblyReferenceHandle), Handle typeOrNamespace = default(Handle))
	{
	}
}
