using System;
using System.Numerics;
using Models.References.Achievement;
using Models.References.Container;
using Models.References.GrandHeist;
using Models.References.Interact;
using Models.References.Inventory;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Door;

[BinarySerializable]
public class LocationDoorDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<DoorDescription> DoorDescriptionFunc { get; }

	public DoorDescription DoorDescription => null;

	public Vector3 WorldPosition { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Quaternion WorldOrientation { get; }

	public Func<UnlockStateDescription> UnlockStateFunc { get; }

	public UnlockStateDescription UnlockState => null;

	public Func<InventoryItemDescription> RequirementItemFunc { get; }

	public InventoryItemDescription RequirementItem => null;

	public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc { get; }

	public LocationSecurityAlarmDescription SecurityAlarmDescription => null;

	public Func<GrandHeistDescription> GrandHeistDescriptionFunc { get; }

	public GrandHeistDescription GrandHeistDescription => null;

	public Func<AchievementDescription> UnlockAchievementDescriptionFunc { get; }

	public AchievementDescription UnlockAchievementDescription => null;

	public DoorOpenDirection OpenDirection { get; }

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
