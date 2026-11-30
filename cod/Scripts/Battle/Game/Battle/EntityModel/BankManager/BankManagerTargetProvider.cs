using System.Collections.Generic;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Models.VigilantNpc;
using Models.References.BankManager;
using Models.References.Battle;

namespace Game.Battle.EntityModel.BankManager
{
	public class BankManagerTargetProvider : TargetActionsProvider
	{
		private readonly LocationBankManagerDescription _locationBankManagerDescription;

		private readonly BankManagerTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly NotificationError _notificationError;

		private readonly INow _now;

		public BankManagerTargetProvider(LocationBankManagerDescription locationBankManagerDescription, BankManagerTargetActions actions, IBattleEntitiesModel battleEntitiesModel, LocalizationKeys localizationKeys, INow now)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}

		private void TryAddOpenBankAccountAction(List<ITargetAction> actions, BattleCharacterModel characterModel, bool hasBankAccount, bool hasCargo, VigilantNpcModel vigilantNpcModel, PlayerRoleDescription targetRole, INow now)
		{
		}
	}
}
