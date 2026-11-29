using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.SafeDoor;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.SafeDoor;

public class SafeDoorTargetActions
{
	private readonly SafeDoorModel _safeDoorModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly BattleInputModel _battleInputModel;

	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	public TargetAction SetDrill { get; }

	public TargetAction RemoveDrill { get; }

	public UnavailableTargetAction HasNoDrill { get; }

	public UnavailableTargetAction HasCargo { get; }

	public SafeDoorTargetActions(SafeDoorModel safeDoorModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent, BattleInputModel battleInputModel, BecomeRobberNotificationModel becomeRobberNotificationModel, IBattleEntitiesModel battleEntitiesModel)
	{
	}

	private void SetDrillAvailable()
	{
	}

	private void RemoveDrillAvailable()
	{
	}

	private void UnavailableWithRobberNotification(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
