using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Prediction.BattleInput;
using Models.References.CumulativeObjects;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building;

public class CumulativeChargerTargetActions
{
	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly BattleInputModel _battleInputModel;

	private readonly UnavailableTargetActionsKeys _unavailableKeys;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly int _entityId;

	public TargetAction BeginCharging { get; }

	public ITargetAction ChargeUnavailableRole { get; }

	public CumulativeChargerTargetActions(CumulativeChargerViewDescriptions viewDescriptions, UnavailableTargetActionsKeys unavailableKeys, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, LocationCumulativeChargerDescription locationDescription, GlobalUISoundModel uiSoundModel, BattleScreenContent content)
	{
	}

	private void Charging()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private void ChargeUnavailable()
	{
	}
}
