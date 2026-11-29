using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Target;
using Game.Battle.Use;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.Container;
using Models.Models.SecurityPanel;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Container;

public class ContainerTargetActions
{
	private readonly BattleInputModel _battleInputModel;

	private readonly ContainerModel _serverModel;

	private readonly UnavailableTargetActionsKeys _unavailableKeys;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

	private readonly UseHintViewDescription _useHints;

	private readonly AvailableTargetActionItem _unlockWithinMultiUnlock;

	private SecurityPanelModel _securityPanelModel;

	private readonly DeferredOpenModel _deferredOpenModel;

	private bool _isUnderAlarm;

	public (UnlockMultiTargetAction Action, TargetActionWithNotificationItem UnlockWithLockpick) MultiUnlock { get; }

	public TargetAction Unlock { get; }

	public TargetAction UnlockWithKey { get; }

	public TargetAction Loot { get; }

	public TargetAction SetDrill { get; }

	public TargetAction RemoveDrill { get; }

	public TargetActionWithNotificationItem UnlockWithKeyItem { get; }

	public TargetActionWithNotificationItem SetDrillItem { get; }

	public MultiTargetAction UnlockWithKeyOrSetDrill { get; }

	public UnavailableTargetAction UnlockUnavailableRole { get; }

	public UnavailableTargetAction KeyRequiredUnavailableRole { get; }

	public UnavailableTargetAction LootUnavailableRole { get; }

	public ContainerTargetActions(BattleModel battleModel, ContainerModel serverModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent)
	{
	}

	private bool AlarmEnabled()
	{
		return false;
	}

	private void UnlockContainer()
	{
	}

	private void UnlockWithLockpick()
	{
	}

	private void SetDrillOnContainer()
	{
	}

	private void RemoveDrillFromContainer()
	{
	}

	private void LootContainer()
	{
	}

	private void UnavailableUnlock()
	{
	}

	private void UnavailableLoot()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	public void UpdateAlarmPictogram()
	{
	}

	private void SetAlarmPictogram(bool isUnderAlarm)
	{
	}
}
