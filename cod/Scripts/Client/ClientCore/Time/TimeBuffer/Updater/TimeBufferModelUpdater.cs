using ClientCore.Time.TimeBuffer.Model;
using Framework.Core.Now;

namespace ClientCore.Time.TimeBuffer.Updater
{
	public class TimeBufferModelUpdater : ITimeBufferModelUpdater
	{
		private readonly ITimeBufferModel _model;

		private readonly INow _now;

		private readonly long _recalcPeriod;

		public TimeBufferModelUpdater(ITimeBufferModel model, INow now, long recalcPeriod)
		{
		}

		public void Update()
		{
		}
	}
}
