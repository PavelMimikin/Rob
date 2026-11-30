using System;
using System.Runtime.CompilerServices;
using Framework.ENetCS.Interop.NativeStructs;
using Framework.ENetCS.Managed;

namespace Framework.Network.Compression
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	internal class CodecCompression : Compression
	{
		private static readonly bool _lengthFirst;

		private static readonly int _dataIndex;

		private static readonly int _lengthIndex;

		private static readonly ENetCompressor.CompressCallback _compress;

		private static readonly ENetCompressor.DecompressCallback _decompress;

		private static readonly ENetCompressor.DestroyCallback _destroy;

		private readonly ICodec _codec;

		public CodecCompression(ICodec codec)
		{
		}

		public override void ApplyTo(Host host)
		{
		}

		[MonoPInvokeCallback(typeof(ENetCompressor.CompressCallback))]
		private static UIntPtr OnCompress(IntPtr context, IntPtr inBuffers, UIntPtr inBufferCount, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit)
		{
			return (UIntPtr)0u;
		}

		[MonoPInvokeCallback(typeof(ENetCompressor.DecompressCallback))]
		private static UIntPtr OnDecompress(IntPtr context, IntPtr inData, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit)
		{
			return (UIntPtr)0u;
		}

		[MonoPInvokeCallback(typeof(ENetCompressor.DestroyCallback))]
		private static void OnDestroy(IntPtr context)
		{
		}
	}
}
