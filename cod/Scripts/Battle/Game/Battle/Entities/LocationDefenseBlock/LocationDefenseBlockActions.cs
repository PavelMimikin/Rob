using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Battle.Use;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.Entities.LocationDefenseBlock
{
	public class LocationDefenseBlockActions
	{
		[CompilerGenerated]
		private readonly TargetAction _003CRepairAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRaidAction_003Ek__BackingField;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly LocationDefenseBlockEntityModel _entityModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public TargetAction RepairAction
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairAction_003Ek__BackingField;
			}
		}

		public TargetAction RaidAction
		{
			[CompilerGenerated]
			get
			{
				return _003CRaidAction_003Ek__BackingField;
			}
		}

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
}
