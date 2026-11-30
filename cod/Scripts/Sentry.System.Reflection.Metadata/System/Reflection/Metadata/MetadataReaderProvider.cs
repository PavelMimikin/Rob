using System.Collections.Immutable;
using System.IO;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	internal sealed class MetadataReaderProvider : IDisposable
	{
		private System.Reflection.Internal.MemoryBlockProvider _blockProviderOpt;

		private System.Reflection.Internal.AbstractMemoryBlock _lazyMetadataBlock;

		private System.Reflection.Metadata.MetadataReader _lazyMetadataReader;

		private readonly object _metadataReaderGuard;

		private MetadataReaderProvider(System.Reflection.Internal.AbstractMemoryBlock metadataBlock)
		{
		}

		private MetadataReaderProvider(System.Reflection.Internal.MemoryBlockProvider blockProvider)
		{
		}

		public unsafe static System.Reflection.Metadata.MetadataReaderProvider FromPortablePdbImage(byte* start, int size)
		{
			return null;
		}

		public unsafe static System.Reflection.Metadata.MetadataReaderProvider FromMetadataImage(byte* start, int size)
		{
			return null;
		}

		public static System.Reflection.Metadata.MetadataReaderProvider FromPortablePdbImage(System.Collections.Immutable.ImmutableArray<byte> image)
		{
			return null;
		}

		public static System.Reflection.Metadata.MetadataReaderProvider FromMetadataImage(System.Collections.Immutable.ImmutableArray<byte> image)
		{
			return null;
		}

		[NullableContext(1)]
		public static System.Reflection.Metadata.MetadataReaderProvider FromPortablePdbStream(Stream stream, System.Reflection.Metadata.MetadataStreamOptions options = System.Reflection.Metadata.MetadataStreamOptions.Default, int size = 0)
		{
			return null;
		}

		[NullableContext(1)]
		public static System.Reflection.Metadata.MetadataReaderProvider FromMetadataStream(Stream stream, System.Reflection.Metadata.MetadataStreamOptions options = System.Reflection.Metadata.MetadataStreamOptions.Default, int size = 0)
		{
			return null;
		}

		public void Dispose()
		{
		}

		[NullableContext(1)]
		public System.Reflection.Metadata.MetadataReader GetMetadataReader(System.Reflection.Metadata.MetadataReaderOptions options = System.Reflection.Metadata.MetadataReaderOptions.Default, [Nullable(2)] MetadataStringDecoder utf8Decoder = null)
		{
			return null;
		}

		private static bool CanReuseReader(System.Reflection.Metadata.MetadataReader reader, System.Reflection.Metadata.MetadataReaderOptions options, MetadataStringDecoder utf8DecoderOpt)
		{
			return false;
		}

		[NullableContext(1)]
		internal System.Reflection.Internal.AbstractMemoryBlock GetMetadataBlock()
		{
			return null;
		}
	}
}
