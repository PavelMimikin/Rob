using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.FurnitureLoot;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.FurnitureLoot;

public class FurnitureLootTargetActions
{
	private readonly int _inventoryEntityId;

	private readonly ObserverRequestModel _observerRequestModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly BattleInputModel _battleInputModel;

	public TargetActionWithNotificationItem OpenInventoryAction { get; }

	public TargetActionWithNotificationItem TakeCargoAction { get; }

	public MultiTargetAction MultiAction { get; }

	public FurnitureLootTargetActions(FurnitureLootModel furnitureModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent screenContent)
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
