using ClientCore.Time.TimeBuffer.Model;
using ClientCore.Time.TimeInitArgsModel;
using ClientCore.Time.TimeInputEventsModel;
using ClientCore.Time.TimeUpdateEventsModel;
using ClientCore.Utils.SmoothValue;
using Framework.Core.Now;

namespace ClientCore.Time;

public class TimeModel
{
	public const float ValueInTimeChangeSpeed = 0.5f;

	public const long EmptyInputTickIndex = -1L;

	public int ServerTickPeriod { get; }

	public ClientServerShiftModel ShiftModel { get; }

	public ITimeInitArgsModel InitArgsModel { get; }

	public ITimeUpdateEventsModel UpdateEventsModel { get; }

	public ITimeInputEventsModel InputEventsModel { get; }

	public ITimeBufferModel InputTimeBufferModel { get; }

	public ITimeBufferModel UpdateTimeBufferModel { get; }

	public ISmoothValue RttSmoothValue { get; }

	public long ServerStartTs { get; set; }

	public ISetNow ServerNow { get; }

	public ISetNow SimulatedNow { get; }

	public ISetNow PlayerNow { get; }

	public long PlayerTickIndex => 0L;

	public long SimulatedTickIndex => 0L;

	public long LastServerUpdateTs { get; set; }

	public long LastGuaranteedDeliveredInputTick { get; set; }

	public long LastPlayerTickIndex { get; set; }

	public bool IsNewPlayerTick { get; set; }

	public TimeModel(INow now, int serverTickPeriod)
	{
	}

	public long GetTickStartTs(long tickIndex)
	{
		return 0L;
	}

	public long GetTickIndexByTs(long ts)
	{
		return 0L;
	}

	public long GetIndexRollback()
	{
		return 0L;
	}
}
