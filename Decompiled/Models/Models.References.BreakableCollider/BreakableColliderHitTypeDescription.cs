using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.BreakableCollider;

public class BreakableColliderHitTypeDescription : EnumItem
{
	private static readonly Enum<BreakableColliderHitTypeDescription> _enum;

	public static ReadOnlyEnum<BreakableColliderHitTypeDescription> Enum => null;

	public static BreakableColliderHitTypeDescription Shot { get; }

	public static BreakableColliderHitTypeDescription MeleeAttack { get; }

	public static BreakableColliderHitTypeDescription LowVelocityCollision { get; }

	public static BreakableColliderHitTypeDescription HighVelocityCollision { get; }

	public static BreakableColliderHitTypeDescription GrenadeDamage { get; }

	public static BreakableColliderHitTypeDescription SimpleDotPhysicsFlyThrough { get; }

	private BreakableColliderHitTypeDescription(string id)
		: base(null, 0)
	{
	}
}
