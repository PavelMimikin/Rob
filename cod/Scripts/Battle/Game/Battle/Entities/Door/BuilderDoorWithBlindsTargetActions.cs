using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.Door;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.WindowBlinds;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Door
{
	public class BuilderDoorWithBlindsTargetActions
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly BuilderDoorEntityModel _entityModel;

		private readonly BattleModel _battleModel;

		private readonly int _windowBlindsEntityId;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _soundModel;

		[CompilerGenerated]
		private readonly List<ITargetActionItem> _003CVariants_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IMultiTargetAction _003CAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003COpenDoorAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CCloseDoorAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CRepairDoorAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003COpenBuilderAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003COpenBlindsAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CCloseBlindsAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CBreachAction_003Ek__BackingField;

		public List<ITargetActionItem> Variants
		{
			[CompilerGenerated]
			get
			{
				return _003CVariants_003Ek__BackingField;
			}
		}

		public IMultiTargetAction Action
		{
			[CompilerGenerated]
			get
			{
				return _003CAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem OpenDoorAction
		{
			[CompilerGenerated]
			get
			{
				return _003COpenDoorAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem CloseDoorAction
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseDoorAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem RepairDoorAction
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairDoorAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem OpenBuilderAction
		{
			[CompilerGenerated]
			get
			{
				return _003COpenBuilderAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem OpenBlindsAction
		{
			[CompilerGenerated]
			get
			{
				return _003COpenBlindsAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem CloseBlindsAction
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseBlindsAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem BreachAction
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachAction_003Ek__BackingField;
			}
		}

		public BuilderDoorWithBlindsTargetActions(DoorViewDescriptions doorViewDescriptions, BuilderDoorTargetActions builderDoorTargetActions, BuilderDoorEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, WindowBlindsModel windowBlindsModel)
		{
		}

		private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void OpenBuilder()
		{
		}

		private void BreachDoor()
		{
		}

		private void OpenCloseUnavailable(LocalizedString localizedString, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void OpenDoor()
		{
		}

		private void RepairDoor()
		{
		}

		private void CloseDoor()
		{
		}

		private void OpenBlinds()
		{
		}

		private void CloseBlinds()
		{
		}
	}
}
