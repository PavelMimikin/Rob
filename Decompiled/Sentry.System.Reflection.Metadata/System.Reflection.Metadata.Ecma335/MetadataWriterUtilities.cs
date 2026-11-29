using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal static class MetadataWriterUtilities
{
	public static SignatureTypeCode GetConstantTypeCode(object? value)
	{
		return SignatureTypeCode.Invalid;
	}

	internal static void SerializeRowCounts(BlobBuilder writer, ImmutableArray<int> rowCounts)
	{
	}
}
