using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.Shelving;
using Models.Prediction.BattleInput;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Shelving;

public class ShelvingTargetActions
{
	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _soundModel;

	private readonly ShelvingsOpenModel _shelvingsOpenModel;

	private readonly ShelvingModel _shelvingModel;

	private readonly GameObject _shelvingSoundEmitter;

	private readonly ShelvingViewDescriptions _shelvingViewDescriptions;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly BattleInputModel _battleInputModel;

	private readonly DeferredOpenModel _deferredOpenModel;

	public (ITargetAction Action, TargetActionWithNotificationItem Open, TargetActionWithNotificationItem TakeCargo) InteractDefault { get; }

	public (ITargetAction Action, TargetActionWithNotificationItem Open, TargetActionWithNotificationItem TakeCargo, TargetActionWithNotificationItem Repair) InteractWithRepair { get; }

	public TargetAction PutCargoOnShelvingAction { get; }

	public TargetAction Breach { get; }

	public ShelvingTargetActions(GlobalModel globalModel, BattleModel battleModel, ShelvingModel shelvingModel, BattleScreenContent content, GameObject shelvingSoundEmitter)
	{
	}

	private void OpenShelving()
	{
	}

	private void BreachShelving()
	{
	}

	private void TakeCargo()
	{
	}

	private void PutCargoOnShelving()
	{
	}

	private void RepairShelving()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
