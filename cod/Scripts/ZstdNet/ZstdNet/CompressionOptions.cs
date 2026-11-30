using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace ZstdNet
{
	public class CompressionOptions : IDisposable
	{
		public const int DefaultCompressionLevel = 3;

		[CompilerGenerated]
		private static readonly CompressionOptions _003CDefault_003Ek__BackingField;

		public readonly int CompressionLevel;

		public readonly byte[] Dictionary;

		public readonly IReadOnlyDictionary<ZSTD_cParameter, int> AdvancedParams;

		internal IntPtr Cdict;

		public static int MinCompressionLevel
		{
			get
			{
				return 0;
			}
		}

		public static int MaxCompressionLevel
		{
			get
			{
				return 0;
			}
		}

		public static CompressionOptions Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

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
}
