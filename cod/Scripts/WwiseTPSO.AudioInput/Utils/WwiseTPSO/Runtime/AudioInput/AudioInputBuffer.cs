using System.Runtime.CompilerServices;

namespace Utils.WwiseTPSO.Runtime.AudioInput
{
	public class AudioInputBuffer
	{
		[CompilerGenerated]
		private unsafe readonly AudioInputBufferData* _003CDataPointer_003Ek__BackingField;

		public AudioInputBufferData Data
		{
			get
			{
				return default(AudioInputBufferData);
			}
		}

		public unsafe AudioInputBufferData* DataPointer
		{
			[CompilerGenerated]
			get
			{
				return _003CDataPointer_003Ek__BackingField;
			}
		}

		~AudioInputBuffer()
		{
		}
	}
}
