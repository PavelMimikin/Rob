using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Global;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class CharacterBattleAssistanceTargetUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly BattleCharacterEntityModel _characterModel;

		private readonly BattleCharacterEntityView _view;

		private BattleAssistanceTargetModel _battleAssistanceTargetModel;

		private bool _isActive;

		public CharacterBattleAssistanceTargetUpdater(GlobalModel globalModel, BattleModel battleModel, BattleCharacterEntityModel characterModel, BattleCharacterEntityView view, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsActive(BattleCharacterModel serverModel)
		{
			return false;
		}

		private void AddTarget()
		{
		}

		private void RemoveTarget()
		{
		}
	}
}
