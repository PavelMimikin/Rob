using Core.Updater;
using Framework.Core.Now;
using Game.Global;

namespace Game.Realm
{
	public class ConfiscationPopupInfoUpdater : IUpdater
	{
		private readonly ConfiscationPopupView _view;

		private readonly ConfiscationDescription _confiscationDescription;

		private readonly INow _now;

		private readonly long _realmLifetimeEndTs;

		public ConfiscationPopupInfoUpdater(GlobalModel globalModel, ConfiscationPopupView view, ConfiscationDescription confiscationDescription)
		{
		}

		public void Update()
		{
		}
	}
}
