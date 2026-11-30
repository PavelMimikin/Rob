using System.Runtime.CompilerServices;
using Game.Battle.CurrencyExchange;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.References.BankManager;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.BankManager
{
	public class BankManagerTargetActions
	{
		private readonly LocationBankManagerDescription _bankManager;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly CurrencyExchangeDialogModel _currencyExchangeDialogModel;

		private readonly OpenBankAccountDialogModel _openBankAccountDialogModel;

		private readonly LocalizedString _bankAccountDepositNotification;

		[CompilerGenerated]
		private readonly TargetAction _003COpenBankAccountAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CCurrencyExchangeAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CBankAccountDepositAction_003Ek__BackingField;

		public TargetAction OpenBankAccountAction
		{
			[CompilerGenerated]
			get
			{
				return _003COpenBankAccountAction_003Ek__BackingField;
			}
		}

		public TargetAction CurrencyExchangeAction
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrencyExchangeAction_003Ek__BackingField;
			}
		}

		public TargetAction BankAccountDepositAction
		{
			[CompilerGenerated]
			get
			{
				return _003CBankAccountDepositAction_003Ek__BackingField;
			}
		}

		public BankManagerTargetActions(LocationBankManagerDescription bankManager, BattleScreenContent screenContent, GlobalModel globalModel, BattleModel battleModel)
		{
		}

		private void OnOpenBankAccountAction()
		{
		}

		private void OnCurrencyExchangeAction()
		{
		}

		private void OnBankAccountDepositAction()
		{
		}

		private void OnUnavailableAction(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
