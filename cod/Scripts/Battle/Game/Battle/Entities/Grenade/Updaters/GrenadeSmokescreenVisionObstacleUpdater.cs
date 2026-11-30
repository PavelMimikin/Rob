using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Grenade.Views;
using Models.References.Grenade;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeSmokescreenVisionObstacleUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeDataInterpolationModel _dataInterpolation;

		private GrenadeDescription _grenadeDescription;

		private GrenadeView _view;

		private INow _now;

		private bool _isTriggered;

		private long _smokescreenEndTs;

		private bool _isBlocked;

		public GrenadeSmokescreenVisionObstacleUpdater Init(GrenadeDataInterpolationModel dataInterpolation, GrenadeDescription grenadeDescription, GrenadeView view, INow now)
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
