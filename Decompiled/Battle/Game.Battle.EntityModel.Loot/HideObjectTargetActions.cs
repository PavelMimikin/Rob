using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using Models.References.HideObject;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Loot;

public class HideObjectTargetActions
{
	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly BattleInputModel _battleInputModel;

	private readonly LocationHideObjectDescription _hideObjectDescription;

	private readonly GlobalUISoundModel _uiSoundModel;

	private bool _isRequesting;

	public (MultiTargetAction Action, TargetActionWithNotificationItem HideInside, TargetActionWithNotificationItem Search) HideAndSearch { get; }

	public HideObjectTargetActions(PersonalNotificationModel personalNotificationModel, LocationHideObjectDescription hideObjectDescription, GlobalUISoundModel uiSoundModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
	{
	}

	private void Hide()
	{
	}

	private void SearchObject()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
