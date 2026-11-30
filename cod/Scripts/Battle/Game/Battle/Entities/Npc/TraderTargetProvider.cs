using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using Game.Targets;
using Models.References.Battle;
using Models.References.Trader;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Npc
{
	public class TraderTargetProvider : TargetActionsProvider
	{
		private readonly NpcView _view;

		private readonly BattleNpcModel _npcModel;

		private readonly TraderTargetActions _traderTargetActions;

		private readonly TalkViewDescriptions _talkViewDescriptions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly LocalizedString _talkInappropriateRoleNotify;

		public TraderTargetProvider(BattleModel battleModel, NpcView view, BattleNpcModel npcModel, TraderTargetActions traderTargetActions, BattleScreenContent battleScreenContent)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}

		private bool GetTraderRequiredPlayerRole(TraderInventoryDescription traderInventory, out PlayerRoleDescription requiredRole)
		{
			requiredRole = null;
			return false;
		}
	}
}
