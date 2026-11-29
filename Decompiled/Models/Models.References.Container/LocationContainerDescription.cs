using System;
using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.EnumItem;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.References.Inventory;
using Models.References.SecurityAlarm;
using References.Attributes;

namespace Models.References.Container;

[BinarySerializable]
public class LocationContainerDescription : EnumItem
{
	public int EntityId { get; }

	public int InventoryEntityId { get; }

	public Func<ContainerDescription> ContainerDescriptionFunc { get; }

	public ContainerDescription ContainerDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 InteractPoint { get; }

	public Func<InventoryItemDescription> RequirementItemFunc { get; }

	public InventoryItemDescription RequirementItem => null;

	public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc { get; }

	public LocationSecurityAlarmDescription SecurityAlarmDescription => null;

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public InteractDescription InteractDescription { get; }

	public bool IsEventContainer { get; }

	public bool IsCashWithdrawalContainer { get; }

	public LocationContainerDescription(string id, int index, int entityId, int inventoryEntityId, Func<ContainerDescription> containerDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, Func<InventoryItemDescription> requirementItemFunc, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, bool isEventContainer, bool isCashWithdrawalContainer)
		: base(null, 0)
	{
	}

	public static LocationContainerDescription New(string id, int index, int entityId, int inventoryEntityId, ContainerDescription containerDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, InventoryItemDescription requirementItem, LocationSecurityAlarmDescription securityAlarmDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, bool isEventContainer, bool isCashWithdrawalContainer)
	{
		return null;
	}
}
