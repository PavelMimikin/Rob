using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Global.Chat;

namespace Game.Battle.Confiscation
{
	public class ConfiscationNotificationModelUpdater : IUpdater
	{
		private const long _epsilonTime = 30000L;

		private readonly GlobalModel _globalModel;

		private readonly ConfiscationModel _confiscationModel;

		private readonly ConfiscationDescription _confiscationDescription;

		private readonly ChatLocalization _chatLocalization;

		private readonly long _realmLifetimeEndTs;

		private readonly INow _now;

		public ConfiscationNotificationModelUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
