using Game.Battle.Target;
using Game.Battle.Use;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.Entities.LocationDefenseBlock;

public class LocationDefenseBlockActions
{
	private readonly GlobalModel _globalModel;

	private readonly BattleModel _battleModel;

	private readonly LocationDefenseBlockEntityModel _entityModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	public TargetAction RepairAction { get; }

	public TargetAction RaidAction { get; }

	public LocationDefenseBlockActions(GlobalModel globalModel, BattleModel battleModel, LocationDefenseBlockEntityModel entityModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, UseHintViewDescription useHintViewDescription)
	{
	}

	private void OnRepairAction()
	{
	}

	private void OnRaidAction()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
