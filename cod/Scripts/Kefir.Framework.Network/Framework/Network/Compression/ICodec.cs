using System;

namespace Framework.Network.Compression
{
	public interface ICodec
	{
		int Compress(ReadOnlySpan<byte> source, Span<byte> destination);

		int Decompress(ReadOnlySpan<byte> source, Span<byte> destination);
	}
}
