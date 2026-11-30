namespace Utils.WwiseTPSO.Runtime.AudioInput
{
	public struct AudioInputBufferData
	{
		public int WriteIndex;

		public int ReadIndex;

		public int IsInitialized;

		public int IsFormatChanged;

		public uint Channels;

		public uint SampleRate;

		public uint PlayingId;

		public int IsPlaying;

		public int IsPrebuffering;

		public int IsReadingActiveSamples;

		public float LastReadingSample;

		public int WriteCount;

		public int ReadCount;

		public int OverflowCount;

		public int UnderrunCount;
	}
}
