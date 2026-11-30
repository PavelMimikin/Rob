using ClientCore.Time.TimeBuffer.Updater;
using Framework.Core.Now;

namespace ClientCore.Time.TimeUpdater
{
	public class TimeUpdater : ITimeUpdater
	{
		private readonly INow _now;

		private readonly TimeModel _time;

		private readonly ClientServerShiftModel _shiftModel;

		private readonly ITimeBufferModelUpdater _inputTimeBufferModelUpdater;

		private readonly ITimeBufferModelUpdater _updateTimeBufferModelUpdater;

		private long _clientTs;

		public TimeUpdater(INow now, TimeModel time)
		{
		}

		public void Update(long rawRtt)
		{
		}

		private void InitTime(long clientTs, long rawRtt)
		{
		}

		private void FillUpdatesShifts(long rtt)
		{
		}

		private void UpdateTime(long previousClientTs, long currentClientTs, long rawRtt)
		{
		}

		private long GetNextServerTickTs(long serverTs)
		{
			return 0L;
		}

		private void FillInputsBuffer()
		{
		}

		private void FillUpdatesBuffer(long clientNow)
		{
		}

		private int CalculateUpdateBufferTime(long clientNow, long simulationNow, long clientReceiveTs, long updateTickIndex)
		{
			return 0;
		}

		private long ClampCalculatedValue(long oldValue, long calculatedValue, float valueChangeSpeed, long dt)
		{
			return 0L;
		}
	}
}
