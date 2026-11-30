using System.Collections.Generic;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.References.BankManager;

namespace Game.Battle.EntityModel.BankManager
{
	public class BankAccountDepositTargetProvider : TargetActionsProvider
	{
		private readonly LocationBankManagerDescription _locationBankManagerDescription;

		private readonly BankManagerTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly NotificationKeys _notificationKeys;

		private readonly INow _now;

		public BankAccountDepositTargetProvider(LocationBankManagerDescription locationBankManagerDescription, BankManagerTargetActions actions, IBattleEntitiesModel battleEntitiesModel, LocalizationKeys localizationKeys, INow now)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
