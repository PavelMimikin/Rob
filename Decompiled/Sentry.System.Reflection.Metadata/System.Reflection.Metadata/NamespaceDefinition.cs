using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;

namespace System.Reflection.Metadata;

internal struct NamespaceDefinition
{
	private readonly NamespaceData _data = null;

	public StringHandle Name => default;

	public NamespaceDefinitionHandle Parent => default;

	public ImmutableArray<NamespaceDefinitionHandle> NamespaceDefinitions => default;

	public ImmutableArray<TypeDefinitionHandle> TypeDefinitions => default;

	public ImmutableArray<ExportedTypeHandle> ExportedTypes => default;

	internal NamespaceDefinition(NamespaceData data)
	{
	}
}
