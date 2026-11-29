using Game.Battle.Entities.Car.Models;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Car;

public class CarUndercarriageTargetActions : ICarUpgradesHolderTargetActions
{
	private readonly int _vehicleId;

	private readonly CarUpgradesHolderOpenModel _carUpgradesHolderOpenModel;

	private readonly WorldEntitiesModel _worldEntitiesModel;

	private readonly ISettlementHelperModel _settlementHelperModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	public TargetAction Open { get; }

	public CarUndercarriageTargetActions(IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, BattleModel battleModel, GlobalModel globalModel, int vehicleId)
	{
	}

	private void OpenUnderCarriage()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	public bool HasAccess()
	{
		return false;
	}
}
