using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Grenade.Views;
using Game.Battle.EntityModel.BattleCharacter.Movement;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeTransformationViewUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeDataInterpolationModel _grenadeDataInterpolationModel;

		private GrenadeRotationModel _grenadeRotation;

		private IMovementModel _movement;

		private GrenadeView _view;

		public GrenadeTransformationViewUpdater Init(GrenadeClientModel client, GrenadeView view)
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
