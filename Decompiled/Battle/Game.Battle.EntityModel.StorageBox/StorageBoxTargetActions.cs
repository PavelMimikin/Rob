using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Targets;
using Models.Models.StorageBox;
using Models.Prediction.BattleInput;
using Models.References.Storage;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.StorageBox;

public class StorageBoxTargetActions
{
	private readonly StorageBoxModel _storageBoxModel;

	private readonly ObserverRequestModel _observerRequestModel;

	private readonly BattleModel _battleModel;

	private readonly GlobalModel _globalModel;

	private readonly BattleInputModel _battleInputModel;

	private readonly LocationStorageDescription _locationStorageDescription;

	private readonly DeferredOpenModel _deferredOpenModel;

	public (ITargetAction Action, TargetActionWithNotificationItem Open, TargetActionWithNotificationItem Repair) OpenAndRepair { get; }

	public TargetAction Open { get; }

	public TargetAction Breach { get; }

	public StorageBoxTargetActions(StorageBoxModel storageBoxModel, BattleScreenContent battleScreenContent, ObserverRequestModel observerRequestModel, BattleModel battleModel, GlobalModel globalModel)
	{
	}

	private void ExecuteOpen()
	{
	}

	private void Repair()
	{
	}

	private void BreachStorageBox()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
