using AK.Wwise;
using Game.Battle.Car;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Prediction.BattleInput;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Car;

public class CarTargetActions
{
	private const float SoundCooldown = 0.5f;

	private readonly BattleInputModel _battleInputModel;

	private readonly CarEntityModel _carEntityModel;

	private readonly InventoryDialogModel _inventoryDialogModel;

	private readonly GameObject _carSoundEmitter;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly Event _attemptToOpenClosedDoor;

	private float _cooldownTs;

	public TargetAction Enter { get; }

	public ITargetAction EnterPoliceCarUnavailable { get; }

	public UnavailableTargetAction UnavailableInteraction { get; }

	public CarTargetActions(BattleInputModel battleInputModel, CarEntityModel carEntityModel, CarViewDescriptions carViewDescriptions, TargetPriorityViewDescription targetPriorityViewDescription, InventoryDialogModel inventoryDialogModel, GameObject carSoundEmitter, LocalizationKeys localizationKeys, PersonalNotificationModel personalNotificationModel)
	{
	}

	private void EnterCar()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
