using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct ManifestResourceTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsImplementationRefSizeSmall;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly int _OffsetOffset;

		private readonly int _FlagsOffset;

		private readonly int _NameOffset;

		private readonly int _ImplementationOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal ManifestResourceTableReader(int numberOfRows, int implementationRefSize, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsImplementationRefSizeSmall = false;
			_IsStringHeapRefSizeSmall = false;
			_OffsetOffset = 0;
			_FlagsOffset = 0;
			_NameOffset = 0;
			_ImplementationOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal StringHandle GetName(ManifestResourceHandle handle)
		{
			return default(StringHandle);
		}

		internal EntityHandle GetImplementation(ManifestResourceHandle handle)
		{
			return default(EntityHandle);
		}

		internal uint GetOffset(ManifestResourceHandle handle)
		{
			return 0u;
		}

		internal ManifestResourceAttributes GetFlags(ManifestResourceHandle handle)
		{
			return (ManifestResourceAttributes)0;
		}
	}
}
