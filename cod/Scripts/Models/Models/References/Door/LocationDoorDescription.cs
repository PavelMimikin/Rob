using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Achievement;
using Models.References.Container;
using Models.References.GrandHeist;
using Models.References.Interact;
using Models.References.Inventory;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Door
{
	[BinarySerializable]
	public class LocationDoorDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<DoorDescription> _003CDoorDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CWorldPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003CWorldOrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<UnlockStateDescription> _003CUnlockStateFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CRequirementItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LocationSecurityAlarmDescription> _003CSecurityAlarmDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<GrandHeistDescription> _003CGrandHeistDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<AchievementDescription> _003CUnlockAchievementDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorOpenDirection _003COpenDirection_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Func<DoorDescription> DoorDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorDescriptionFunc_003Ek__BackingField;
			}
		}

		public DoorDescription DoorDescription
		{
			get
			{
				return null;
			}
		}

		public Vector3 WorldPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldPosition_003Ek__BackingField;
			}
		}

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public Quaternion WorldOrientation
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldOrientation_003Ek__BackingField;
			}
		}

		public Func<UnlockStateDescription> UnlockStateFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockStateFunc_003Ek__BackingField;
			}
		}

		public UnlockStateDescription UnlockState
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> RequirementItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRequirementItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription RequirementItem
		{
			get
			{
				return null;
			}
		}

		public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarmDescriptionFunc_003Ek__BackingField;
			}
		}

		public LocationSecurityAlarmDescription SecurityAlarmDescription
		{
			get
			{
				return null;
			}
		}

		public Func<GrandHeistDescription> GrandHeistDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CGrandHeistDescriptionFunc_003Ek__BackingField;
			}
		}

		public GrandHeistDescription GrandHeistDescription
		{
			get
			{
				return null;
			}
		}

		public Func<AchievementDescription> UnlockAchievementDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockAchievementDescriptionFunc_003Ek__BackingField;
			}
		}

		public AchievementDescription UnlockAchievementDescription
		{
			get
			{
				return null;
			}
		}

		public DoorOpenDirection OpenDirection
		{
			[CompilerGenerated]
			get
			{
				return _003COpenDirection_003Ek__BackingField;
			}
		}

		public LocationDoorDescription(string id, int index, int entityId, Func<DoorDescription> doorDescriptionFunc, Vector3 worldPosition, Quaternion worldOrientation, Func<UnlockStateDescription> unlockStateFunc, Func<InventoryItemDescription> requirementItemFunc, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, Func<GrandHeistDescription> grandHeistDescriptionFunc, Func<AchievementDescription> unlockAchievementDescriptionFunc, DoorOpenDirection openDirection)
			: base(null, 0)
		{
		}

		public int GetBreakableColliderEntityId(int index)
		{
			return 0;
		}

		public static LocationDoorDescription New(string id, int index, int entityId, DoorDescription doorDescription, Vector3 worldPosition, Quaternion worldOrientation, UnlockStateDescription unlockState, InventoryItemDescription requirementItem, LocationSecurityAlarmDescription securityAlarmDescription, GrandHeistDescription grandHeistDescription, AchievementDescription unlockAchievementDescription, DoorOpenDirection openDirection)
		{
			return null;
		}
	}
}
