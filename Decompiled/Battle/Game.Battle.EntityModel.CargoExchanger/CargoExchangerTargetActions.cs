using System;
using Game.Battle.CargoExchanger;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Prediction.BattleInput;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CargoExchanger;

public class CargoExchangerTargetActions
{
	private readonly BattleInputModel _battleInputModel;

	private readonly BattleScreenContent _battleScreenContent;

	private readonly CargoExchangerDialogModel _cargoExchangerDialogModel;

	private readonly CargoExchangerEntityModel _cargoExchangerEntityModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _soundModel;

	private readonly GameObject _soundEmitter;

	private readonly CargoExchangerViewDescriptions _cargoExchangerViewDescriptions;

	private readonly ClientCodexModel _clientCodexModel;

	public TargetAction Put { get; }

	public ITargetAction Open { get; }

	public TargetAction Arrest { get; }

	public TargetAction Take { get; }

	public CargoExchangerTargetActions(CargoExchangerEntityModel cargoExchangerEntityModel, GameObject soundEmitter, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent)
	{
	}

	private void ArrestCargoOrMoney()
	{
	}

	private void OpenDialogCargoExchanger()
	{
	}

	private void TakeMoney()
	{
	}

	private void PutCargo()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private TargetAction CreateTakeMoneyTargetAction(Action action, Action<LocalizedString, PersonalNotificationActionIds> invalidAction)
	{
		return null;
	}

	private TargetAction CreateArrestCargoTargetAction(Action action, Action<LocalizedString, PersonalNotificationActionIds> invalidAction)
	{
		return null;
	}

	private AvailableTargetAction CreateOpenCargoRoleTargetAction(Action action)
	{
		return null;
	}

	private TargetAction CreatePutCargoTargetAction(Action validAction, Action<LocalizedString, PersonalNotificationActionIds> invalidAction, string pictogram)
	{
		return null;
	}
}
