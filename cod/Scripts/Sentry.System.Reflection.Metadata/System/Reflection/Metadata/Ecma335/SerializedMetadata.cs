using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class SerializedMetadata
	{
		[Nullable(0)]
		internal readonly System.Collections.Immutable.ImmutableArray<int> StringMap;

		internal readonly BlobBuilder StringHeap;

		internal readonly MetadataSizes Sizes;

		public SerializedMetadata(MetadataSizes sizes, BlobBuilder stringHeap, [Nullable(0)] System.Collections.Immutable.ImmutableArray<int> stringMap)
		{
		}
	}
}
