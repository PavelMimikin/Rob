using System;
using System.Runtime.InteropServices;

namespace ZstdNet
{
	internal static class ExternMethods
	{
		internal struct ZSTD_bounds
		{
			public UIntPtr error;

			public int lowerBound;

			public int upperBound;
		}

		public enum ZSTD_ResetDirective
		{
			ZSTD_reset_session_only = 1,
			ZSTD_reset_parameters = 2,
			ZSTD_reset_session_and_parameters = 3
		}

		public enum ZSTD_EndDirective
		{
			ZSTD_e_continue = 0,
			ZSTD_e_flush = 1,
			ZSTD_e_end = 2
		}

		internal struct ZSTD_Buffer
		{
			public IntPtr buffer;

			public UIntPtr size;

			public UIntPtr pos;

			public bool IsFullyConsumed
			{
				get
				{
					return false;
				}
			}

			public ZSTD_Buffer(UIntPtr pos, UIntPtr size)
			{
				buffer = (IntPtr)0;
				this.size = (UIntPtr)0u;
				this.pos = (UIntPtr)0u;
			}
		}

		private const string DllName = "libzstd";

		public const ulong ZSTD_CONTENTSIZE_UNKNOWN = ulong.MaxValue;

		public const ulong ZSTD_CONTENTSIZE_ERROR = 18446744073709551614uL;

		[PreserveSig]
		public static extern UIntPtr ZDICT_trainFromBuffer(byte[] dictBuffer, UIntPtr dictBufferCapacity, byte[] samplesBuffer, UIntPtr[] samplesSizes, uint nbSamples);

		[PreserveSig]
		public static extern uint ZDICT_isError(UIntPtr code);

		[PreserveSig]
		public static extern IntPtr ZDICT_getErrorName(UIntPtr code);

		[PreserveSig]
		public static extern IntPtr ZSTD_createCCtx();

		[PreserveSig]
		public static extern UIntPtr ZSTD_freeCCtx(IntPtr cctx);

		[PreserveSig]
		public static extern IntPtr ZSTD_createDCtx();

		[PreserveSig]
		public static extern UIntPtr ZSTD_freeDCtx(IntPtr cctx);

		[PreserveSig]
		public static extern UIntPtr ZSTD_compressCCtx(IntPtr ctx, IntPtr dst, UIntPtr dstCapacity, IntPtr src, UIntPtr srcSize, int compressionLevel);

		[PreserveSig]
		public static extern UIntPtr ZSTD_compressCCtx(IntPtr ctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize, int compressionLevel);

		public static UIntPtr ZSTD_compressCCtx(IntPtr ctx, Span<byte> dst, UIntPtr dstCapacity, ReadOnlySpan<byte> src, UIntPtr srcSize, int compressionLevel)
		{
			return (UIntPtr)0u;
		}

		[PreserveSig]
		public static extern UIntPtr ZSTD_decompressDCtx(IntPtr ctx, IntPtr dst, UIntPtr dstCapacity, IntPtr src, UIntPtr srcSize);

		[PreserveSig]
		public static extern UIntPtr ZSTD_decompressDCtx(IntPtr ctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize);

		public static UIntPtr ZSTD_decompressDCtx(IntPtr ctx, Span<byte> dst, UIntPtr dstCapacity, ReadOnlySpan<byte> src, UIntPtr srcSize)
		{
			return (UIntPtr)0u;
		}

		[PreserveSig]
		public static extern UIntPtr ZSTD_compress2(IntPtr ctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize);

		public static UIntPtr ZSTD_compress2(IntPtr ctx, Span<byte> dst, UIntPtr dstCapacity, ReadOnlySpan<byte> src, UIntPtr srcSize)
		{
			return (UIntPtr)0u;
		}

		[PreserveSig]
		public static extern IntPtr ZSTD_createCDict(byte[] dict, UIntPtr dictSize, int compressionLevel);

		[PreserveSig]
		public static extern UIntPtr ZSTD_freeCDict(IntPtr cdict);

		[PreserveSig]
		public static extern UIntPtr ZSTD_compress_usingCDict(IntPtr cctx, IntPtr dst, UIntPtr dstCapacity, IntPtr src, UIntPtr srcSize, IntPtr cdict);

		[PreserveSig]
		public static extern UIntPtr ZSTD_compress_usingCDict(IntPtr cctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize, IntPtr cdict);

		public static UIntPtr ZSTD_compress_usingCDict(IntPtr cctx, Span<byte> dst, UIntPtr dstCapacity, ReadOnlySpan<byte> src, UIntPtr srcSize, IntPtr cdict)
		{
			return (UIntPtr)0u;
		}

		[PreserveSig]
		public static extern IntPtr ZSTD_createDDict(byte[] dict, UIntPtr dictSize);

		[PreserveSig]
		public static extern UIntPtr ZSTD_freeDDict(IntPtr ddict);

		[PreserveSig]
		public static extern UIntPtr ZSTD_decompress_usingDDict(IntPtr dctx, IntPtr dst, UIntPtr dstCapacity, IntPtr src, UIntPtr srcSize, IntPtr ddict);

		[PreserveSig]
		public static extern UIntPtr ZSTD_decompress_usingDDict(IntPtr dctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize, IntPtr ddict);

		public static UIntPtr ZSTD_decompress_usingDDict(IntPtr dctx, Span<byte> dst, UIntPtr dstCapacity, ReadOnlySpan<byte> src, UIntPtr srcSize, IntPtr ddict)
		{
			return (UIntPtr)0u;
		}

		[PreserveSig]
		public static extern ulong ZSTD_getDecompressedSize(IntPtr src, UIntPtr srcSize);

		[PreserveSig]
		public static extern ulong ZSTD_getFrameContentSize(IntPtr src, UIntPtr srcSize);

		[PreserveSig]
		public static extern ulong ZSTD_getFrameContentSize(ref byte src, UIntPtr srcSize);

		public static ulong ZSTD_getFrameContentSize(ReadOnlySpan<byte> src, UIntPtr srcSize)
		{
			return 0uL;
		}

		[PreserveSig]
		public static extern int ZSTD_maxCLevel();

		[PreserveSig]
		public static extern int ZSTD_minCLevel();

		[PreserveSig]
		public static extern UIntPtr ZSTD_compressBound(UIntPtr srcSize);

		[PreserveSig]
		public static extern uint ZSTD_isError(UIntPtr code);

		[PreserveSig]
		public static extern IntPtr ZSTD_getErrorName(UIntPtr code);

		[PreserveSig]
		public static extern UIntPtr ZSTD_CCtx_reset(IntPtr cctx, ZSTD_ResetDirective reset);

		[PreserveSig]
		public static extern ZSTD_bounds ZSTD_cParam_getBounds(ZSTD_cParameter cParam);

		[PreserveSig]
		public static extern UIntPtr ZSTD_CCtx_setParameter(IntPtr cctx, ZSTD_cParameter param, int value);

		[PreserveSig]
		public static extern UIntPtr ZSTD_DCtx_reset(IntPtr dctx, ZSTD_ResetDirective reset);

		[PreserveSig]
		public static extern ZSTD_bounds ZSTD_dParam_getBounds(ZSTD_dParameter dParam);

		[PreserveSig]
		public static extern UIntPtr ZSTD_DCtx_setParameter(IntPtr dctx, ZSTD_dParameter param, int value);

		[PreserveSig]
		public static extern IntPtr ZSTD_createCStream();

		[PreserveSig]
		public static extern UIntPtr ZSTD_freeCStream(IntPtr zcs);

		[PreserveSig]
		public static extern UIntPtr ZSTD_initCStream(IntPtr zcs, int compressionLevel);

		[PreserveSig]
		public static extern UIntPtr ZSTD_compressStream(IntPtr zcs, ref ZSTD_Buffer output, ref ZSTD_Buffer input);

		[PreserveSig]
		public static extern UIntPtr ZSTD_flushStream(IntPtr zcs, ref ZSTD_Buffer output);

		[PreserveSig]
		public static extern UIntPtr ZSTD_endStream(IntPtr zcs, ref ZSTD_Buffer output);

		[PreserveSig]
		public static extern UIntPtr ZSTD_CStreamInSize();

		[PreserveSig]
		public static extern UIntPtr ZSTD_CStreamOutSize();

		[PreserveSig]
		public static extern IntPtr ZSTD_createDStream();

		[PreserveSig]
		public static extern UIntPtr ZSTD_freeDStream(IntPtr zds);

		[PreserveSig]
		public static extern UIntPtr ZSTD_initDStream(IntPtr zds);

		[PreserveSig]
		public static extern UIntPtr ZSTD_decompressStream(IntPtr zds, ref ZSTD_Buffer output, ref ZSTD_Buffer input);

		[PreserveSig]
		public static extern UIntPtr ZSTD_DStreamInSize();

		[PreserveSig]
		public static extern UIntPtr ZSTD_DStreamOutSize();

		[PreserveSig]
		public static extern UIntPtr ZSTD_compressStream2(IntPtr zcs, ref ZSTD_Buffer output, ref ZSTD_Buffer input, ZSTD_EndDirective endOp);

		[PreserveSig]
		public static extern UIntPtr ZSTD_initDStream_usingDDict(IntPtr zds, IntPtr dict);

		[PreserveSig]
		public static extern UIntPtr ZSTD_initCStream_usingCDict(IntPtr zds, IntPtr dict);

		[PreserveSig]
		public static extern UIntPtr ZSTD_CCtx_refCDict(IntPtr cctx, IntPtr cdict);

		[PreserveSig]
		public static extern UIntPtr ZSTD_DCtx_refDDict(IntPtr cctx, IntPtr cdict);
	}
}
