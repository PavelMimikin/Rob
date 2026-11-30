using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.Entities.HubTrader
{
	public class VendorTreeTargetProvider : TargetActionsProvider
	{
		private readonly BattleModel _battleModel;

		private readonly VendorTreeTargetActions _actions;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public VendorTreeTargetProvider(BattleModel battleModel, VendorTreeTargetActions actions, BattleScreenContent battleScreenContent)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
