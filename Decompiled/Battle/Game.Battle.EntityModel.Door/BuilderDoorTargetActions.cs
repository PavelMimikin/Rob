using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Door;

public class BuilderDoorTargetActions
{
	private readonly BattleInputModel _battleInputModel;

	private readonly BuilderDoorEntityModel _entityModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _soundModel;

	public TargetAction Open { get; }

	public TargetAction Close { get; }

	public BuilderDoorTargetActions(DoorViewDescriptions doorViewDescriptions, BuilderDoorEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, TargetActionPriority priority)
	{
	}

	private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private void OpenDoor()
	{
	}

	private void CloseDoor()
	{
	}
}
