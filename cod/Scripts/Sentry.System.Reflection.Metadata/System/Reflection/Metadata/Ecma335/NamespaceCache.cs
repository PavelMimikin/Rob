using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class NamespaceCache
	{
		private class NamespaceDataBuilder
		{
			public readonly NamespaceDefinitionHandle Handle;

			public readonly StringHandle Name;

			public readonly string FullName;

			public NamespaceDefinitionHandle Parent;

			public System.Collections.Immutable.ImmutableArray<NamespaceDefinitionHandle>.Builder Namespaces;

			public System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle>.Builder TypeDefinitions;

			public System.Collections.Immutable.ImmutableArray<ExportedTypeHandle>.Builder ExportedTypes;

			private NamespaceData _frozen;

			public NamespaceDataBuilder(NamespaceDefinitionHandle handle, StringHandle name, string fullName)
			{
			}

			public NamespaceData Freeze()
			{
				return null;
			}

			public void MergeInto(NamespaceDataBuilder other)
			{
			}
		}

		private readonly System.Reflection.Metadata.MetadataReader _metadataReader;

		private readonly object _namespaceTableAndListLock;

		private Dictionary<NamespaceDefinitionHandle, NamespaceData> _namespaceTable;

		private NamespaceData _rootNamespace;

		private uint _virtualNamespaceCounter;

		internal bool CacheIsRealized
		{
			get
			{
				return false;
			}
		}

		internal NamespaceCache(System.Reflection.Metadata.MetadataReader reader)
		{
		}

		internal string GetFullName(NamespaceDefinitionHandle handle)
		{
			return null;
		}

		internal NamespaceData GetRootNamespace()
		{
			return null;
		}

		internal NamespaceData GetNamespaceData(NamespaceDefinitionHandle handle)
		{
			return null;
		}

		private StringHandle GetSimpleName(NamespaceDefinitionHandle fullNamespaceHandle, int segmentIndex = int.MaxValue)
		{
			return default(StringHandle);
		}

		private void PopulateNamespaceTable()
		{
		}

		private void MergeDuplicateNamespaces(Dictionary<NamespaceDefinitionHandle, NamespaceDataBuilder> table, out Dictionary<string, NamespaceDataBuilder> stringTable)
		{
			stringTable = null;
		}

		private NamespaceDataBuilder SynthesizeNamespaceData(string fullName, NamespaceDefinitionHandle realChild)
		{
			return null;
		}

		private void LinkChildDataToParentData(NamespaceDataBuilder child, NamespaceDataBuilder parent)
		{
		}

		private void LinkChildToParentNamespace(Dictionary<string, NamespaceDataBuilder> existingNamespaces, NamespaceDataBuilder realChild, ref List<NamespaceDataBuilder> virtualNamespaces)
		{
		}

		private void ResolveParentChildRelationships(Dictionary<string, NamespaceDataBuilder> namespaces, out List<NamespaceDataBuilder> virtualNamespaces)
		{
			virtualNamespaces = null;
		}

		private void PopulateTableWithTypeDefinitions(Dictionary<NamespaceDefinitionHandle, NamespaceDataBuilder> table)
		{
		}

		private void PopulateTableWithExportedTypes(Dictionary<NamespaceDefinitionHandle, NamespaceDataBuilder> table)
		{
		}

		private void EnsureNamespaceTableIsPopulated()
		{
		}
	}
}
