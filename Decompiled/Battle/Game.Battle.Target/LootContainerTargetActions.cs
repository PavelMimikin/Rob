using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Target;

public class LootContainerTargetActions
{
	private readonly int _inventoryEntityId;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly BattleInputModel _battleInputModel;

	private readonly ObserverRequestModel _observerRequestModel;

	public TargetActionWithNotificationItem OpenInventoryAction { get; }

	public TargetActionWithNotificationItem TakeCargoAction { get; }

	public MultiTargetAction MultiAction { get; }

	public LootContainerTargetActions(int entityId, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent screenContent)
	{
	}

	private void OpenInventoryDialog()
	{
	}

	private void TakeCargo()
	{
	}

	private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
