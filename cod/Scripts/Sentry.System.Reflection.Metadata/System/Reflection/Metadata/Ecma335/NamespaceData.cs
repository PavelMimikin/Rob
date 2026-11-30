using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	internal sealed class NamespaceData
	{
		public readonly StringHandle Name;

		[Nullable(1)]
		public readonly string FullName;

		public readonly NamespaceDefinitionHandle Parent;

		public readonly System.Collections.Immutable.ImmutableArray<NamespaceDefinitionHandle> NamespaceDefinitions;

		public readonly System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle> TypeDefinitions;

		public readonly System.Collections.Immutable.ImmutableArray<ExportedTypeHandle> ExportedTypes;

		public NamespaceData(StringHandle name, [Nullable(1)] string fullName, NamespaceDefinitionHandle parent, System.Collections.Immutable.ImmutableArray<NamespaceDefinitionHandle> namespaceDefinitions, System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle> typeDefinitions, System.Collections.Immutable.ImmutableArray<ExportedTypeHandle> exportedTypes)
		{
		}
	}
}
