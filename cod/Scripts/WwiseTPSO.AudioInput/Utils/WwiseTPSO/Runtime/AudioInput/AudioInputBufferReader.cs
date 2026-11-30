namespace Utils.WwiseTPSO.Runtime.AudioInput
{
	public static class AudioInputBufferReader
	{
		private const int _prebufferSize = 4096;

		private const int _bufferOverflowThreshold = 12288;

		private const int _samplesToKeepWhenOverflow = 4096;

		private const int _overflowCrossfadeSize = 256;

		private const float _activeSampleThreshold = 0.003f;

		public unsafe static void StartReading(uint playingId, AudioInputBufferData* data)
		{
		}

		public unsafe static bool Read(AudioInputBufferData* data, float* output, int samplesToRead)
		{
			return false;
		}

		public unsafe static void StopReading(AudioInputBufferData* data)
		{
		}
	}
}
