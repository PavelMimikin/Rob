using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.SecurityPanel;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.SecurityAlarm;

public class SecurityPanelTargetActions
{
	private readonly BattleInputModel _battleInputModel;

	private readonly SecurityPanelModel _serverModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly UnavailableTargetActionsKeys _unavailableKeys;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

	public TargetAction Hack { get; }

	public TargetAction Repair { get; }

	public ITargetAction HackUnavailableRole { get; }

	public ITargetAction RepairUnavailableRole { get; }

	public SecurityPanelTargetActions(BattleModel battleModel, SecurityPanelModel serverModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent screenContent)
	{
	}

	private void HackSecurityPanel()
	{
	}

	private void RepairSecurityPanel()
	{
	}

	private void UnavailableHack()
	{
	}

	private void UnavailableRepair()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
