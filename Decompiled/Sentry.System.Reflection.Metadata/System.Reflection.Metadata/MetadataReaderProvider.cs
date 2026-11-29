using System.Collections.Immutable;
using System.IO;
using System.Reflection.Internal;

namespace System.Reflection.Metadata;

internal sealed class MetadataReaderProvider : IDisposable
{
	private MemoryBlockProvider _blockProviderOpt;

	private AbstractMemoryBlock _lazyMetadataBlock;

	private MetadataReader _lazyMetadataReader;

	private readonly object _metadataReaderGuard;

	private MetadataReaderProvider(AbstractMemoryBlock metadataBlock)
	{
	}

	private MetadataReaderProvider(MemoryBlockProvider blockProvider)
	{
	}

	public unsafe static MetadataReaderProvider FromPortablePdbImage(byte* start, int size)
	{
		return null;
	}

	public unsafe static MetadataReaderProvider FromMetadataImage(byte* start, int size)
	{
		return null;
	}

	public static MetadataReaderProvider FromPortablePdbImage(ImmutableArray<byte> image)
	{
		return null;
	}

	public static MetadataReaderProvider FromMetadataImage(ImmutableArray<byte> image)
	{
		return null;
	}

	public static MetadataReaderProvider FromPortablePdbStream(Stream stream, MetadataStreamOptions options = MetadataStreamOptions.Default, int size = 0)
	{
		return null;
	}

	public static MetadataReaderProvider FromMetadataStream(Stream stream, MetadataStreamOptions options = MetadataStreamOptions.Default, int size = 0)
	{
		return null;
	}

	public void Dispose()
	{
	}

	public MetadataReader GetMetadataReader(MetadataReaderOptions options = MetadataReaderOptions.Default, MetadataStringDecoder? utf8Decoder = null)
	{
		return null;
	}

	private static bool CanReuseReader(MetadataReader reader, MetadataReaderOptions options, MetadataStringDecoder utf8DecoderOpt)
	{
		return false;
	}

	internal AbstractMemoryBlock GetMetadataBlock()
	{
		return null;
	}
}
