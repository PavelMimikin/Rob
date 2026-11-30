using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	internal static class MetadataWriterUtilities
	{
		[NullableContext(2)]
		public static SignatureTypeCode GetConstantTypeCode(object value)
		{
			return SignatureTypeCode.Invalid;
		}

		internal static void SerializeRowCounts([Nullable(1)] BlobBuilder writer, System.Collections.Immutable.ImmutableArray<int> rowCounts)
		{
		}
	}
}
