using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.BattleCharacter.Movement;

namespace Game.Battle.GrenadeExplosion
{
	public class GrenadesFlashExplosionModelUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadesExplosionsModel _grenadesExplosionsModel;

		private ClientGrenadeTriggerModel _grenadeTriggerModel;

		private SetMovementModel _movementModel;

		public GrenadesFlashExplosionModelUpdater Init(GrenadesExplosionsModel grenadesExplosionsModel, ClientGrenadeTriggerModel grenadeTriggerModel, SetMovementModel movementModel)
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
