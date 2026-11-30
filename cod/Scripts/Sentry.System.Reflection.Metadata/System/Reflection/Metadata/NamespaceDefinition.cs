using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	internal struct NamespaceDefinition
	{
		private readonly NamespaceData _data;

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public NamespaceDefinitionHandle Parent
		{
			get
			{
				return default(NamespaceDefinitionHandle);
			}
		}

		public System.Collections.Immutable.ImmutableArray<NamespaceDefinitionHandle> NamespaceDefinitions
		{
			get
			{
				return default(System.Collections.Immutable.ImmutableArray<NamespaceDefinitionHandle>);
			}
		}

		public System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle> TypeDefinitions
		{
			get
			{
				return default(System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle>);
			}
		}

		public System.Collections.Immutable.ImmutableArray<ExportedTypeHandle> ExportedTypes
		{
			get
			{
				return default(System.Collections.Immutable.ImmutableArray<ExportedTypeHandle>);
			}
		}

		[NullableContext(1)]
		internal NamespaceDefinition(NamespaceData data)
		{
			_data = null;
		}
	}
}
