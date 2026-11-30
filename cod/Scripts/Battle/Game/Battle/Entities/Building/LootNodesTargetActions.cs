using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Battle.Use;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Prediction.BattleInput;
using Models.References.LootNode;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building
{
	public class LootNodesTargetActions
	{
		private readonly NotificationError _notificationError;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly LocationLootNodeDescription _locationLootNodeDescription;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly int _lootNodeEntityId;

		private readonly LootNodeDescription _lootNodeDescription;

		private readonly LootNodeLootDescription _lootNodeLootDescription;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly UseHintViewDescription _useHints;

		private bool _isRequesting;

		private bool _isAlarmEnabled;

		[CompilerGenerated]
		private readonly List<ITargetActionItem> _003CVariants_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MultiTargetAction _003CAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CLootingAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CUnlockAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CUnlockWithLockpickAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CUnlockWithoutLockpickAction_003Ek__BackingField;

		public List<ITargetActionItem> Variants
		{
			[CompilerGenerated]
			get
			{
				return _003CVariants_003Ek__BackingField;
			}
		}

		public MultiTargetAction Action
		{
			[CompilerGenerated]
			get
			{
				return _003CAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem LootingAction
		{
			[CompilerGenerated]
			get
			{
				return _003CLootingAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem UnlockAction
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem UnlockWithLockpickAction
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockWithLockpickAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem UnlockWithoutLockpickAction
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockWithoutLockpickAction_003Ek__BackingField;
			}
		}

		public LootNodesTargetActions(LootNodeViewDescriptions lootNodeViewDescriptions, HintTipKeys hintTipKeys, NotificationError notificationError, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, LocationLootNodeDescription locationLootNodeDescription, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent)
		{
		}

		public bool AlarmEnabled()
		{
			return false;
		}

		private void UnlockWithLockpick()
		{
		}

		private void Unlock()
		{
		}

		private void BeginNodeLooting()
		{
		}

		private void UnavailableUnlock(LocalizedString notification, PersonalNotificationActionIds id)
		{
		}

		private void UnavailableLooting(LocalizedString notification, PersonalNotificationActionIds id)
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
