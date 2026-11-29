using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityTargetActions
{
	private readonly BattleInputModel _battleInputModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly Text<int> _getAccessHint;

	private readonly int _entityId;

	public TargetAction GetAccess { get; }

	public TargetAction ResetAccess { get; }

	public TargetAction RepairAccess { get; }

	public AccessEntityTargetActions(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, AccessEntityViewDescription viewDescription, TargetPriorityViewDescription priority, UnavailableTargetActionsKeys unavailableKeys, int entityId)
	{
	}

	public void UpdateAccessItemCount(int count)
	{
	}

	private void StartGetAccess()
	{
	}

	private void StartResetAccess()
	{
	}

	private void UnavailableGetAccess(LocalizedString invalidNotification, PersonalNotificationActionIds id)
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
