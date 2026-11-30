using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Models.Models.RegionUserRealm;

namespace Game.Realm
{
	public class ConfiscationPopupTriggerUpdater : IUpdater
	{
		private readonly RegionUserRealmModel _realmModel;

		private readonly ConfiscationPopupModel _confiscationPopupModel;

		private readonly ConfiscationDescription _confiscationDescription;

		private readonly ConfiscationModel _confiscationModel;

		private readonly long _realmLifetimeEndTs;

		private readonly INow _now;

		public ConfiscationPopupTriggerUpdater(ConfiscationPopupModel confiscationPopupModel, ConfiscationDescription confiscationDescription, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
