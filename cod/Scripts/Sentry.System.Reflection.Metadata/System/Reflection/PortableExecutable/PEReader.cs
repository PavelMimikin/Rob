using System.Collections.Immutable;
using System.IO;
using System.Reflection.Internal;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class PEReader : IDisposable
	{
		[CompilerGenerated]
		private readonly bool _003CIsLoadedImage_003Ek__BackingField;

		private System.Reflection.Internal.MemoryBlockProvider _peImage;

		private System.Reflection.PortableExecutable.PEHeaders _lazyPEHeaders;

		private System.Reflection.Internal.AbstractMemoryBlock _lazyMetadataBlock;

		private System.Reflection.Internal.AbstractMemoryBlock _lazyImageBlock;

		private System.Reflection.Internal.AbstractMemoryBlock[] _lazyPESectionBlocks;

		public bool IsLoadedImage
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLoadedImage_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.PEHeaders PEHeaders
		{
			get
			{
				return null;
			}
		}

		public bool IsEntireImageAvailable
		{
			get
			{
				return false;
			}
		}

		public bool HasMetadata
		{
			get
			{
				return false;
			}
		}

		[NullableContext(0)]
		public unsafe PEReader(byte* peImage, int size)
		{
		}

		[NullableContext(0)]
		public unsafe PEReader(byte* peImage, int size, bool isLoadedImage)
		{
		}

		public PEReader(Stream peStream)
		{
		}

		public PEReader(Stream peStream, System.Reflection.PortableExecutable.PEStreamOptions options)
		{
		}

		public PEReader(Stream peStream, System.Reflection.PortableExecutable.PEStreamOptions options, int size)
		{
		}

		[NullableContext(0)]
		public PEReader(System.Collections.Immutable.ImmutableArray<byte> peImage)
		{
		}

		public void Dispose()
		{
		}

		private System.Reflection.Internal.MemoryBlockProvider GetPEImage()
		{
			return null;
		}

		private void InitializePEHeaders()
		{
		}

		private static System.Reflection.PortableExecutable.PEHeaders ReadPEHeadersNoLock(Stream stream, long imageStartPosition, int imageSize, bool isLoadedImage)
		{
			return null;
		}

		private System.Reflection.Internal.AbstractMemoryBlock GetEntireImageBlock()
		{
			return null;
		}

		private System.Reflection.Internal.AbstractMemoryBlock GetMetadataBlock()
		{
			return null;
		}

		private System.Reflection.Internal.AbstractMemoryBlock GetPESectionBlock(int index)
		{
			return null;
		}

		public System.Reflection.PortableExecutable.PEMemoryBlock GetEntireImage()
		{
			return default(System.Reflection.PortableExecutable.PEMemoryBlock);
		}

		public System.Reflection.PortableExecutable.PEMemoryBlock GetMetadata()
		{
			return default(System.Reflection.PortableExecutable.PEMemoryBlock);
		}

		public System.Reflection.PortableExecutable.PEMemoryBlock GetSectionData(int relativeVirtualAddress)
		{
			return default(System.Reflection.PortableExecutable.PEMemoryBlock);
		}

		public System.Reflection.PortableExecutable.PEMemoryBlock GetSectionData(string sectionName)
		{
			return default(System.Reflection.PortableExecutable.PEMemoryBlock);
		}

		[NullableContext(0)]
		public System.Collections.Immutable.ImmutableArray<System.Reflection.PortableExecutable.DebugDirectoryEntry> ReadDebugDirectory()
		{
			return default(System.Collections.Immutable.ImmutableArray<System.Reflection.PortableExecutable.DebugDirectoryEntry>);
		}

		[NullableContext(0)]
		internal static System.Collections.Immutable.ImmutableArray<System.Reflection.PortableExecutable.DebugDirectoryEntry> ReadDebugDirectoryEntries(System.Reflection.Metadata.BlobReader reader)
		{
			return default(System.Collections.Immutable.ImmutableArray<System.Reflection.PortableExecutable.DebugDirectoryEntry>);
		}

		private System.Reflection.Internal.AbstractMemoryBlock GetDebugDirectoryEntryDataBlock(System.Reflection.PortableExecutable.DebugDirectoryEntry entry)
		{
			return null;
		}

		public System.Reflection.PortableExecutable.CodeViewDebugDirectoryData ReadCodeViewDebugDirectoryData(System.Reflection.PortableExecutable.DebugDirectoryEntry entry)
		{
			return default(System.Reflection.PortableExecutable.CodeViewDebugDirectoryData);
		}

		internal static System.Reflection.PortableExecutable.CodeViewDebugDirectoryData DecodeCodeViewDebugDirectoryData(System.Reflection.Internal.AbstractMemoryBlock block)
		{
			return default(System.Reflection.PortableExecutable.CodeViewDebugDirectoryData);
		}

		public PdbChecksumDebugDirectoryData ReadPdbChecksumDebugDirectoryData(System.Reflection.PortableExecutable.DebugDirectoryEntry entry)
		{
			return default(PdbChecksumDebugDirectoryData);
		}

		internal static PdbChecksumDebugDirectoryData DecodePdbChecksumDebugDirectoryData(System.Reflection.Internal.AbstractMemoryBlock block)
		{
			return default(PdbChecksumDebugDirectoryData);
		}

		[NullableContext(2)]
		public bool TryOpenAssociatedPortablePdb([Nullable(1)] string peImagePath, [Nullable(new byte[] { 1, 1, 2 })] Func<string, Stream> pdbFileStreamProvider, out System.Reflection.Metadata.MetadataReaderProvider pdbReaderProvider, out string pdbPath)
		{
			pdbReaderProvider = null;
			pdbPath = null;
			return false;
		}

		private bool TryOpenCodeViewPortablePdb(System.Reflection.PortableExecutable.DebugDirectoryEntry codeViewEntry, string peImageDirectory, Func<string, Stream> pdbFileStreamProvider, out System.Reflection.Metadata.MetadataReaderProvider provider, out string pdbPath, ref Exception errorToReport)
		{
			provider = null;
			pdbPath = null;
			return false;
		}

		private bool TryOpenPortablePdbFile(string path, System.Reflection.Metadata.BlobContentId id, Func<string, Stream> pdbFileStreamProvider, out System.Reflection.Metadata.MetadataReaderProvider provider, ref Exception errorToReport)
		{
			provider = null;
			return false;
		}

		private void TryOpenEmbeddedPortablePdb(System.Reflection.PortableExecutable.DebugDirectoryEntry embeddedPdbEntry, ref bool openedEmbeddedPdb, ref System.Reflection.Metadata.MetadataReaderProvider provider, ref Exception errorToReport)
		{
		}

		public System.Reflection.Metadata.MetadataReaderProvider ReadEmbeddedPortablePdbDebugDirectoryData(System.Reflection.PortableExecutable.DebugDirectoryEntry entry)
		{
			return null;
		}

		internal static void ValidateEmbeddedPortablePdbVersion(System.Reflection.PortableExecutable.DebugDirectoryEntry entry)
		{
		}

		[NullableContext(0)]
		internal static System.Collections.Immutable.ImmutableArray<byte> DecodeEmbeddedPortablePdbDebugDirectoryData([Nullable(1)] System.Reflection.Internal.AbstractMemoryBlock block)
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}
	}
}
