using System.Numerics;
using Models.References.BreakableCollider;

namespace Game.Battle.LocationEffects;

public readonly struct LocationBreakableHit
{
	public BreakableColliderHitTypeDescription Type { get; } = null;

	public Vector3 LocalPosition { get; } = default;

	public Vector3 LocalDirection { get; } = default;

	public LocationBreakableHit(BreakableColliderHitTypeDescription type, Vector3 localPosition, Vector3 localDirection)
	{
	}
}
