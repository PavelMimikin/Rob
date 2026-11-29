using System.Collections.Generic;
using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal sealed class PortablePdbBuilder
{
	private Blob _pdbIdBlob;

	private readonly MethodDefinitionHandle _entryPoint;

	private readonly MetadataBuilder _builder;

	private readonly SerializedMetadata _serializedMetadata;

	public string MetadataVersion => null;

	public ushort FormatVersion => 0;

	public Func<IEnumerable<Blob>, BlobContentId> IdProvider { get; }

	public PortablePdbBuilder(MetadataBuilder tablesAndHeaps, ImmutableArray<int> typeSystemRowCounts, MethodDefinitionHandle entryPoint, Func<IEnumerable<Blob>, BlobContentId>? idProvider = null)
	{
	}

	private static void ValidateTypeSystemRowCounts(ImmutableArray<int> typeSystemRowCounts)
	{
	}

	private void SerializeStandalonePdbStream(BlobBuilder builder)
	{
	}

	public BlobContentId Serialize(BlobBuilder builder)
	{
		return default;
	}
}
