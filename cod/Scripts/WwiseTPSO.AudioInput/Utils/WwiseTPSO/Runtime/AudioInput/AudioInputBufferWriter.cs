using System;

namespace Utils.WwiseTPSO.Runtime.AudioInput
{
	public static class AudioInputBufferWriter
	{
		private const float _shortToFloat = 3.0517578E-05f;

		private const float _maxSampleAmplitude = 0.95f;

		public static void SetFormat(AudioInputBuffer audioInputBuffer, uint channels, uint sampleRate)
		{
		}

		public static void Write(AudioInputBuffer audioInputBuffer, Span<short> input)
		{
		}
	}
}
