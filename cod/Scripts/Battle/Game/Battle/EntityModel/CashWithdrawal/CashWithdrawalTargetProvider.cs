using System.Collections.Generic;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.LocationEvents;
using Game.Battle.Target;
using Game.Targets;
using Models.References.CashWithdrawal;

namespace Game.Battle.EntityModel.CashWithdrawal
{
	public class CashWithdrawalTargetProvider : TargetActionsProvider
	{
		private readonly LocationCashWithdrawalDescription _locationCashWithdrawalDescription;

		private readonly CashWithdrawalTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly NotificationError _notificationError;

		private readonly LocationEventModel _locationEventModel;

		private readonly INow _now;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly bool _hideTakeCashActionWhileHasNotBankAccount;

		public override bool IsCashWithdrawalTargetProviderCrutch
		{
			get
			{
				return false;
			}
		}

		public CashWithdrawalTargetProvider(LocationCashWithdrawalDescription locationCashWithdrawalDescription, CashWithdrawalTargetActions actions, IBattleEntitiesModel battleEntitiesModel, LocalizationKeys localizationKeys, LocationEventModel locationEventModel, INow now, bool hideTakeCashActionWhileHasNotBankAccount)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
