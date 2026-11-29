using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.SecurityPanel;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Door;

public class LocationDoorTargetActions
{
	private readonly BattleInputModel _battleInputModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly LocationDoorEntityModel _entityModel;

	private readonly BattleScreenContent _battleScreenContent;

	private readonly UnavailableTargetActionsKeys _unavailableKeys;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _soundModel;

	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

	private SecurityPanelModel _securityPanelModel;

	private readonly AvailableTargetActionItem _unlockDoorWithinMultiUnlock;

	private bool _isAlarmEnabled;

	public (UnlockMultiTargetAction Action, TargetActionWithNotificationItem UnlockWithLockpick) MultiUnlock { get; }

	public TargetAction Unlock { get; }

	public TargetAction UnlockWithKey { get; }

	public TargetAction Open { get; }

	public TargetAction Close { get; }

	public UnavailableTargetAction UnlockUnavailableRole { get; }

	public UnavailableTargetAction UnlockWithKeyUnavailableRole { get; }

	public LocationDoorTargetActions(DoorViewDescriptions doorViewDescriptions, LocationDoorEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, TargetActionPriority priority)
	{
	}

	private void OpenCloseUnavailable(LocalizedString localizedString, PersonalNotificationActionIds id)
	{
	}

	private bool AlarmEnabled()
	{
		return false;
	}

	private void UnlockDoor()
	{
	}

	private void UnlockWithLockpickDoor()
	{
	}

	private void OpenDoor()
	{
	}

	private void CloseDoor()
	{
	}

	private void UnavailableUnlock()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	public void UpdateAlarmEnabled()
	{
	}

	private void SetAlarmPictogram(bool isAlarmEnabled)
	{
	}
}
