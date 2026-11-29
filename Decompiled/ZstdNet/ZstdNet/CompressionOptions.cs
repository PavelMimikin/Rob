using System;
using System.Collections.Generic;

namespace ZstdNet;

public class CompressionOptions : IDisposable
{
	public const int DefaultCompressionLevel = 3;

	public readonly int CompressionLevel;

	public readonly byte[] Dictionary;

	public readonly IReadOnlyDictionary<ZSTD_cParameter, int> AdvancedParams;

	internal IntPtr Cdict;

	public static int MinCompressionLevel => 0;

	public static int MaxCompressionLevel => 0;

	public static CompressionOptions Default { get; }

	public CompressionOptions(int compressionLevel)
	{
	}

	public CompressionOptions(byte[] dict, int compressionLevel = 3)
	{
	}

	public CompressionOptions(byte[] dict, IReadOnlyDictionary<ZSTD_cParameter, int> advancedParams, int compressionLevel = 3)
	{
	}

	internal void ApplyCompressionParams(IntPtr cctx)
	{
	}

	~CompressionOptions()
	{
	}

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}
}
