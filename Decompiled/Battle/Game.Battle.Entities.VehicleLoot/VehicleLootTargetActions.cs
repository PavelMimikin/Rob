using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.EntityModel.VehicleLoot;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.VehicleLoot;

public class VehicleLootTargetActions
{
	private readonly BattleModel _battleModel;

	private readonly BattleInputModel _battleInputModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly VehicleLootEntityModel _entityModel;

	private readonly int _entityId;

	private readonly UnavailableTargetActionsKeys _unavailableKeys;

	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly ObserverRequestModel _observerRequestModel;

	public ITargetAction Open { get; }

	public ITargetAction Arrest { get; }

	public ITargetAction UnavailableRole { get; }

	public VehicleLootTargetActions(GlobalModel globalModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, VehicleLootEntityModel entityModel, BattleScreenContent battleScreenContent)
	{
	}

	private void UnavailableWithHighlightBecomeRobber()
	{
	}

	private void UnavailableOpenLootTrunk()
	{
	}

	private void UnavailableTakeCargoTrunk()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private void ArrestAction()
	{
	}

	private void OpenLoot()
	{
	}

	private void TakeCargo()
	{
	}

	private bool CanOpenLoot()
	{
		return false;
	}

	private bool CanTakeCargo()
	{
		return false;
	}
}
