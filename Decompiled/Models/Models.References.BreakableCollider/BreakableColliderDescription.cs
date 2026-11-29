using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BreakableCollider;

[BinarySerializable]
public class BreakableColliderDescription : MyEnumItem
{
	public byte Surface { get; }

	public int Hit { get; }

	public bool IsBreakableByVehicleCollision { get; }

	public bool IsBreakableByShot { get; }

	public bool IsBreakableByMelee { get; }

	public bool IsBreakableByGrenadeDamage { get; }

	public bool IsBreakableBySimpleDotPhysicsFlyThrough { get; }

	public bool IncreaseDetentionPointsForBreak { get; }

	public BreakableColliderDescription(string id, int index, byte surface, int hit, bool isBreakableByVehicleCollision, bool isBreakableByShot, bool isBreakableByMelee, bool isBreakableByGrenadeDamage, bool isBreakableBySimpleDotPhysicsFlyThrough, bool increaseDetentionPointsForBreak)
		: base(null, 0)
	{
	}
}
