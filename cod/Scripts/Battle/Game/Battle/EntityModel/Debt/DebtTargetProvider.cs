using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.Target;
using Game.Targets;
using Models.References;

namespace Game.Battle.EntityModel.Debt
{
	public class DebtTargetProvider : TargetActionsProvider
	{
		private readonly BattleModel _battleModel;

		private readonly BattleModeDescription _battleMode;

		private readonly DebtTargetActions _targetActions;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly NotificationError _notificationError;

		public DebtTargetProvider(BattleModel battleModel, BattleModeDescription battleMode, DebtTargetActions targetActions, BattleScreenContent battleScreenContent)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
