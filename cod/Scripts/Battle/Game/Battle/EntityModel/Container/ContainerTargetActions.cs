using System;
using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Target;
using Game.Battle.Use;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.Container;
using Models.Models.SecurityPanel;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerTargetActions
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly ContainerModel _serverModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly UseHintViewDescription _useHints;

		private readonly AvailableTargetActionItem _unlockWithinMultiUnlock;

		private SecurityPanelModel _securityPanelModel;

		private readonly DeferredOpenModel _deferredOpenModel;

		private bool _isUnderAlarm;

		[TupleElementNames(new string[] { "Action", "UnlockWithLockpick" })]
		[CompilerGenerated]
		private readonly ValueTuple<UnlockMultiTargetAction, TargetActionWithNotificationItem> _003CMultiUnlock_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CUnlock_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CUnlockWithKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CSetDrill_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRemoveDrill_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CUnlockWithKeyItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CSetDrillItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MultiTargetAction _003CUnlockWithKeyOrSetDrill_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CUnlockUnavailableRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CKeyRequiredUnavailableRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CLootUnavailableRole_003Ek__BackingField;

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

		public TargetAction Loot
		{
			[CompilerGenerated]
			get
			{
				return _003CLoot_003Ek__BackingField;
			}
		}

		public TargetAction SetDrill
		{
			[CompilerGenerated]
			get
			{
				return _003CSetDrill_003Ek__BackingField;
			}
		}

		public TargetAction RemoveDrill
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveDrill_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem UnlockWithKeyItem
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockWithKeyItem_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem SetDrillItem
		{
			[CompilerGenerated]
			get
			{
				return _003CSetDrillItem_003Ek__BackingField;
			}
		}

		public MultiTargetAction UnlockWithKeyOrSetDrill
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockWithKeyOrSetDrill_003Ek__BackingField;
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

		public UnavailableTargetAction KeyRequiredUnavailableRole
		{
			[CompilerGenerated]
			get
			{
				return _003CKeyRequiredUnavailableRole_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction LootUnavailableRole
		{
			[CompilerGenerated]
			get
			{
				return _003CLootUnavailableRole_003Ek__BackingField;
			}
		}

		public ContainerTargetActions(BattleModel battleModel, ContainerModel serverModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent)
		{
		}

		private bool AlarmEnabled()
		{
			return false;
		}

		private void UnlockContainer()
		{
		}

		private void UnlockWithLockpick()
		{
		}

		private void SetDrillOnContainer()
		{
		}

		private void RemoveDrillFromContainer()
		{
		}

		private void LootContainer()
		{
		}

		private void UnavailableUnlock()
		{
		}

		private void UnavailableLoot()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		public void UpdateAlarmPictogram()
		{
		}

		private void SetAlarmPictogram(bool isUnderAlarm)
		{
		}
	}
}
