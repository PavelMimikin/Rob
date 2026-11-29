using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Door;

[BinarySerializable]
public class DoorDescription : MyEnumItem
{
	public long UnlockTime { get; }

	public long StateChangeCooldownTime { get; }

	public IReadOnlyList<SwingDoorPartDescription> SwingParts { get; }

	public IReadOnlyList<SlideDoorPartDescription> SlideParts { get; }

	public IReadOnlyList<DoorPartDescription> Parts { get; }

	public ReadOnlyEnum<DoorBreakableColliderDescription> BreakableColliders { get; }

	public int UnlockCumulativePoints { get; }

	public OBB LocalOBBForOpenedForwardState { get; }

	public OBB LocalOBBForOpenedBackwardState { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public DoorDescription(string id, int index, long unlockTime, long stateChangeCooldownTime, IReadOnlyList<SwingDoorPartDescription> swingParts, IReadOnlyList<SlideDoorPartDescription> slideParts, ReadOnlyEnum<DoorBreakableColliderDescription> breakableColliders, int unlockCumulativePoints, OBB localOBBForOpenedForwardState, OBB localOBBForOpenedBackwardState, Vector3 interactPoint, InteractDescription interactDescription)
		: base(null, 0)
	{
	}
}
