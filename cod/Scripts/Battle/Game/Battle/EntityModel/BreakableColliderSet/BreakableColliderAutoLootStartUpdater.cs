using Core.Updater;
using Models.Models.BreakableCollider;
using Models.Models.BreakeColliderModel;
using Models.Models.MeleeAttack;
using Models.Prediction.BattleInput;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableColliderAutoLootStartUpdater : IStoppedUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly BreakColliderModel _breakColliderModel;

		private readonly BreakableColliderModel _breakableColliderServerModel;

		private readonly MeleeAttackModel _meleeAttack;

		private readonly IEntityModel _lootEntity;

		public BreakableColliderAutoLootStartUpdater(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, BreakableColliderModel breakableColliderModel, IEntityModel lootEntity)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
