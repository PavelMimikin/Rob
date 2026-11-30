using Framework.Core.Now;

namespace ClientCore.Time.TimeUpdater
{
	public class UserTimeUpdater : IUserTimeUpdater
	{
		private readonly INow _now;

		private readonly UserTimeModel _time;

		private readonly ClientServerShiftModel _shiftModel;

		public UserTimeUpdater(INow now, UserTimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
