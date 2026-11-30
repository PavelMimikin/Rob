using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.BattleCharacter.Movement;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadePositionModelUpdater : UpdaterPoolItem, IUpdater
	{
		private SetMovementModel _setMovement;

		private GrenadeDrawTsModel _drawTsModel;

		private GrenadeDataInterpolationModel _interpolationModel;

		private GrenadeSynchronizePositionWithOwnerModel _synchronize;

		private GrenadeViewDescriptions _grenadeViewDescriptions;

		public GrenadePositionModelUpdater Init(SetMovementModel setMovement, GrenadeDrawTsModel drawTsModel, GrenadeDataInterpolationModel interpolationModel, GrenadeSynchronizePositionWithOwnerModel synchronize, GrenadeViewDescriptions grenadeViewDescriptions)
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
