using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.References;
using Models.References.Barter;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Trader
{
	public class BarterTraderTargetProvider : TargetActionsProvider
	{
		private readonly BarterTraderTargetActions _actions;

		private readonly BattleModeDescription _battleMode;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly TalkViewDescriptions _talkViewDescriptions;

		private readonly BarterTraderView _view;

		private readonly LocalizedString _talkInappropriateRoleNotify;

		public BarterTraderTargetProvider(BarterTraderTargetActions actions, BattleModel battleModel, BattleScreenContent content, BattleModeDescription battleModeDescription, BarterTraderView view, LocationBarterTraderDescription barterTraderDescription)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}

		private void ValidateBarter(BattleCharacterModel player, List<ITargetAction> actions)
		{
		}

		private void ValidateTalk(BattleCharacterModel player, List<ITargetAction> actions)
		{
		}

		private LocalizedString GetInvalidDescription(BattleCharacterModel player)
		{
			return null;
		}
	}
}
