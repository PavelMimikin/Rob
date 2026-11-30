using System;
using System.Collections.Generic;

namespace Utils.WwiseTPSO.Runtime.AudioInput
{
	internal static class AudioInputBuffersPool
	{
		private const int _bufferAlignment = 16;

		private static readonly Stack<IntPtr> _data;

		public unsafe static AudioInputBufferData* Get()
		{
			return null;
		}

		public unsafe static void Release(AudioInputBufferData* data)
		{
		}

		public unsafe static void Clear(AudioInputBufferData* data)
		{
		}
	}
}
