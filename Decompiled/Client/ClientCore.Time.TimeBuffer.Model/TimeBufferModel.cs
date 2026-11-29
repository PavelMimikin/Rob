using ClientCore.Utils.AverageValue;
using Framework.Core.Now;

namespace ClientCore.Time.TimeBuffer.Model;

public class TimeBufferModel : ITimeBufferModel
{
	private readonly long _startBufferSize;

	private readonly IAverageValue _times;

	public long TargetTime { get; }

	public long Step { get; }

	public long MinBufferSize { get; }

	public long MaxBufferSize { get; }

	public long BufferSize { get; set; }

	public long RecalcTs { get; set; }

	public float AverageTime => 0f;

	public TimeBufferModel(INow now, long targetTime, long minBufferSize, long maxBufferSize, long step, long startBufferSize, long recalcPeriod)
	{
	}

	public void AddTime(int time)
	{
	}

	public void Reset()
	{
	}

	public bool TryGetAverageTime(out float averageTime)
	{
		averageTime = default;
		return false;
	}

	public float GetDeviation(float averageTime)
	{
		return 0f;
	}
}
