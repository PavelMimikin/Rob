using System.Collections.Generic;
using Game.Battle.EntityModel.Door;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.WindowBlinds;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Door;

public class BuilderDoorWithBlindsTargetActions
{
	private readonly BattleInputModel _battleInputModel;

	private readonly BuilderDoorEntityModel _entityModel;

	private readonly BattleModel _battleModel;

	private readonly int _windowBlindsEntityId;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _soundModel;

	public List<ITargetActionItem> Variants { get; }

	public IMultiTargetAction Action { get; }

	public TargetActionWithNotificationItem OpenDoorAction { get; }

	public TargetActionWithNotificationItem CloseDoorAction { get; }

	public TargetActionWithNotificationItem RepairDoorAction { get; }

	public TargetActionWithNotificationItem OpenBuilderAction { get; }

	public TargetActionWithNotificationItem OpenBlindsAction { get; }

	public TargetActionWithNotificationItem CloseBlindsAction { get; }

	public TargetActionWithNotificationItem BreachAction { get; }

	public BuilderDoorWithBlindsTargetActions(DoorViewDescriptions doorViewDescriptions, BuilderDoorTargetActions builderDoorTargetActions, BuilderDoorEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, WindowBlindsModel windowBlindsModel)
	{
	}

	private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private void OpenBuilder()
	{
	}

	private void BreachDoor()
	{
	}

	private void OpenCloseUnavailable(LocalizedString localizedString, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private void OpenDoor()
	{
	}

	private void RepairDoor()
	{
	}

	private void CloseDoor()
	{
	}

	private void OpenBlinds()
	{
	}

	private void CloseBlinds()
	{
	}
}
