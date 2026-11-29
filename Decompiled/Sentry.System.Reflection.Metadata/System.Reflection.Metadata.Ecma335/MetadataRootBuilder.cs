using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal sealed class MetadataRootBuilder
{
	private const string DefaultMetadataVersionString = "v4.0.30319";

	internal static readonly ImmutableArray<int> EmptyRowCounts;

	private readonly MetadataBuilder _tablesAndHeaps;

	private readonly SerializedMetadata _serializedMetadata;

	public string MetadataVersion { get; }

	public bool SuppressValidation { get; }

	public MetadataSizes Sizes => null;

	public MetadataRootBuilder(MetadataBuilder tablesAndHeaps, string? metadataVersion = null, bool suppressValidation = false)
	{
	}

	public void Serialize(BlobBuilder builder, int methodBodyStreamRva, int mappedFieldDataStreamRva)
	{
	}
}
