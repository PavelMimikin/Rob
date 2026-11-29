using Game.Battle.CurrencyExchange;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.References.BankManager;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.BankManager;

public class BankManagerTargetActions
{
	private readonly LocationBankManagerDescription _bankManager;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly CurrencyExchangeDialogModel _currencyExchangeDialogModel;

	private readonly OpenBankAccountDialogModel _openBankAccountDialogModel;

	private readonly LocalizedString _bankAccountDepositNotification;

	public TargetAction OpenBankAccountAction { get; }

	public TargetAction CurrencyExchangeAction { get; }

	public TargetAction BankAccountDepositAction { get; }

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
