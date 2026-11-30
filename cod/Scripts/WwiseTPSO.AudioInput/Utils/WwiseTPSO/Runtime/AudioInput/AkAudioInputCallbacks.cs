using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AOT;
using Unity.Burst;

namespace Utils.WwiseTPSO.Runtime.AudioInput
{
	[BurstCompile]
	internal static class AkAudioInputCallbacks
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private unsafe delegate void GetFormatDelegate(uint playingId, void* audioFormat);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private unsafe delegate byte GetSamplesDelegate(uint playingId, float* samples, uint channelIndex, uint frames);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		internal unsafe delegate void GetFormat_0000000B_0024PostfixBurstDelegate(uint playingId, void* audioFormat);

		internal static class GetFormat_0000000B_0024BurstDirectCall
		{
			private static IntPtr Pointer;

			[BurstDiscard]
			private static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
			}

			private static IntPtr GetFunctionPointer()
			{
				return (IntPtr)0;
			}

			public unsafe static void Invoke(uint playingId, void* audioFormat)
			{
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		internal unsafe delegate byte GetSamples_0000000C_0024PostfixBurstDelegate(uint playingId, float* samples, uint channelIndex, uint frames);

		internal static class GetSamples_0000000C_0024BurstDirectCall
		{
			private static IntPtr Pointer;

			[BurstDiscard]
			private static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
			}

			private static IntPtr GetFunctionPointer()
			{
				return (IntPtr)0;
			}

			public unsafe static byte Invoke(uint playingId, float* samples, uint channelIndex, uint frames)
			{
				return 0;
			}
		}

		private static readonly FunctionPointer<GetFormatDelegate> _getFormat;

		private static readonly FunctionPointer<GetSamplesDelegate> _getSamples;

		public static IntPtr GetFormatPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public static IntPtr GetSamplesPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		[BurstCompile(CompileSynchronously = true)]
		[MonoPInvokeCallback(typeof(GetFormatDelegate))]
		private unsafe static void GetFormat(uint playingId, void* audioFormat)
		{
		}

		[BurstCompile(CompileSynchronously = true)]
		[MonoPInvokeCallback(typeof(GetSamplesDelegate))]
		private unsafe static byte GetSamples(uint playingId, float* samples, uint channelIndex, uint frames)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[BurstCompile(CompileSynchronously = true)]
		[MonoPInvokeCallback(typeof(GetFormatDelegate))]
		internal unsafe static void GetFormat_0024BurstManaged(uint playingId, void* audioFormat)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[BurstCompile(CompileSynchronously = true)]
		[MonoPInvokeCallback(typeof(GetSamplesDelegate))]
		internal unsafe static byte GetSamples_0024BurstManaged(uint playingId, float* samples, uint channelIndex, uint frames)
		{
			return 0;
		}
	}
}
