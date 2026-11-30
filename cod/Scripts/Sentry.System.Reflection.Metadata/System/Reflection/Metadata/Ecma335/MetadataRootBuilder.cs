using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class MetadataRootBuilder
	{
		private const string DefaultMetadataVersionString = "v4.0.30319";

		[Nullable(0)]
		internal static readonly System.Collections.Immutable.ImmutableArray<int> EmptyRowCounts;

		private readonly MetadataBuilder _tablesAndHeaps;

		private readonly SerializedMetadata _serializedMetadata;

		[CompilerGenerated]
		private readonly string _003CMetadataVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CSuppressValidation_003Ek__BackingField;

		public string MetadataVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMetadataVersion_003Ek__BackingField;
			}
		}

		public bool SuppressValidation
		{
			[CompilerGenerated]
			get
			{
				return _003CSuppressValidation_003Ek__BackingField;
			}
		}

		public MetadataSizes Sizes
		{
			get
			{
				return null;
			}
		}

		public MetadataRootBuilder(MetadataBuilder tablesAndHeaps, [Nullable(2)] string metadataVersion = null, bool suppressValidation = false)
		{
		}

		public void Serialize(BlobBuilder builder, int methodBodyStreamRva, int mappedFieldDataStreamRva)
		{
		}
	}
}
