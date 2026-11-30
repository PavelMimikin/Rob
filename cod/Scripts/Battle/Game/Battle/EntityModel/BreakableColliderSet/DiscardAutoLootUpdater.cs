using Core.Updater;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class DiscardAutoLootUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly AutoLootAfterBreakColliderModel _autoLootAfterBreak;

		private readonly BattleCharacterModel _character;

		public DiscardAutoLootUpdater(IBattleEntitiesModel battleEntitiesModel, AutoLootAfterBreakColliderModel autoLootAfterBreak, BattleCharacterModel character)
		{
		}

		public void Update()
		{
		}
	}
}
