using System;
using System.Collections.Generic;

namespace ZstdNet
{
	public class DecompressionOptions : IDisposable
	{
		public readonly byte[] Dictionary;

		public readonly IReadOnlyDictionary<ZSTD_dParameter, int> AdvancedParams;

		internal IntPtr Ddict;

		public DecompressionOptions()
		{
		}

		public DecompressionOptions(byte[] dict)
		{
		}

		public DecompressionOptions(byte[] dict, IReadOnlyDictionary<ZSTD_dParameter, int> advancedParams)
		{
		}

		internal void ApplyDecompressionParams(IntPtr dctx)
		{
		}

		~DecompressionOptions()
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
