using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Grenade.Views;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeViewUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeView _grenadeView;

		private GrenadeDrawTsModel _grenadeDrawTsModel;

		private GrenadeDataInterpolationModel _dataInterpolationModel;

		private bool _isTriggered;

		private bool _isVisible;

		public GrenadeViewUpdater Init(GrenadeView grenadeView, GrenadeClientModel grenadeClientModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
