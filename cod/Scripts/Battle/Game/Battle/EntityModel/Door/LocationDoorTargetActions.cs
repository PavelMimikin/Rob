using System;
using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.SecurityPanel;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Door
{
	public class LocationDoorTargetActions
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationDoorEntityModel _entityModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private SecurityPanelModel _securityPanelModel;

		private readonly AvailableTargetActionItem _unlockDoorWithinMultiUnlock;

		private bool _isAlarmEnabled;

		[TupleElementNames(new string[] { "Action", "UnlockWithLockpick" })]
		[CompilerGenerated]
		private readonly ValueTuple<UnlockMultiTargetAction, TargetActionWithNotificationItem> _003CMultiUnlock_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CUnlock_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CUnlockWithKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003COpen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CClose_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CUnlockUnavailableRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CUnlockWithKeyUnavailableRole_003Ek__BackingField;

		[TupleElementNames(new string[] { "Action", "UnlockWithLockpick" })]
		public ValueTuple<UnlockMultiTargetAction, TargetActionWithNotificationItem> MultiUnlock
		{
			[CompilerGenerated]
			get
			{
				return _003CMultiUnlock_003Ek__BackingField;
			}
		}

		public TargetAction Unlock
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlock_003Ek__BackingField;
			}
		}

		public TargetAction UnlockWithKey
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockWithKey_003Ek__BackingField;
			}
		}

		public TargetAction Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public TargetAction Close
		{
			[CompilerGenerated]
			get
			{
				return _003CClose_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction UnlockUnavailableRole
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockUnavailableRole_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction UnlockWithKeyUnavailableRole
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockWithKeyUnavailableRole_003Ek__BackingField;
			}
		}

		public LocationDoorTargetActions(DoorViewDescriptions doorViewDescriptions, LocationDoorEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, TargetActionPriority priority)
		{
		}

		private void OpenCloseUnavailable(LocalizedString localizedString, PersonalNotificationActionIds id)
		{
		}

		private bool AlarmEnabled()
		{
			return false;
		}

		private void UnlockDoor()
		{
		}

		private void UnlockWithLockpickDoor()
		{
		}

		private void OpenDoor()
		{
		}

		private void CloseDoor()
		{
		}

		private void UnavailableUnlock()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		public void UpdateAlarmEnabled()
		{
		}

		private void SetAlarmPictogram(bool isAlarmEnabled)
		{
		}
	}
}
