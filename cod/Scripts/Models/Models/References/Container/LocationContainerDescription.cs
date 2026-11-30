using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.References.Inventory;
using Models.References.SecurityAlarm;
using References.Attributes;

namespace Models.References.Container
{
	[BinarySerializable]
	public class LocationContainerDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CInventoryEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<ContainerDescription> _003CContainerDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CRequirementItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LocationSecurityAlarmDescription> _003CSecurityAlarmDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreStaticBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsEventContainer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsCashWithdrawalContainer_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public int InventoryEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryEntityId_003Ek__BackingField;
			}
		}

		public Func<ContainerDescription> ContainerDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CContainerDescriptionFunc_003Ek__BackingField;
			}
		}

		public ContainerDescription ContainerDescription
		{
			get
			{
				return null;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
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

		public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreStaticBodies_003Ek__BackingField;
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

		public bool IsEventContainer
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEventContainer_003Ek__BackingField;
			}
		}

		public bool IsCashWithdrawalContainer
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCashWithdrawalContainer_003Ek__BackingField;
			}
		}

		public LocationContainerDescription(string id, int index, int entityId, int inventoryEntityId, Func<ContainerDescription> containerDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, Func<InventoryItemDescription> requirementItemFunc, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, bool isEventContainer, bool isCashWithdrawalContainer)
			: base(null, 0)
		{
		}

		public static LocationContainerDescription New(string id, int index, int entityId, int inventoryEntityId, ContainerDescription containerDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, InventoryItemDescription requirementItem, LocationSecurityAlarmDescription securityAlarmDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, bool isEventContainer, bool isCashWithdrawalContainer)
		{
			return null;
		}
	}
}
