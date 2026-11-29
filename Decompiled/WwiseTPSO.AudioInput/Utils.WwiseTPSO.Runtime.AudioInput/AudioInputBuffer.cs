namespace Utils.WwiseTPSO.Runtime.AudioInput;

public class AudioInputBuffer
{
	public AudioInputBufferData Data => default;

	public unsafe AudioInputBufferData* DataPointer { get; }

	~AudioInputBuffer()
	{
	}
}
