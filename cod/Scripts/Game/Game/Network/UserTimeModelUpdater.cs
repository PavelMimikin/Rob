using ClientCore.Time.TimeUpdater;
using Core.Updater;

namespace Game.Network
{
	public class UserTimeModelUpdater : IUpdater
	{
		private readonly IUserTimeUpdater _userTimeUpdater;

		public UserTimeModelUpdater(IUserTimeUpdater userTimeUpdater)
		{
		}

		public void Update()
		{
		}
	}
}
