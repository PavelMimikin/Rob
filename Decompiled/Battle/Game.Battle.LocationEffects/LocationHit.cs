using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Weapon;

namespace Game.Battle.LocationEffects;

public readonly struct LocationHit
{
	public PhysicsBodyId BodyId { get; } = default;

	public Vector3 Position { get; } = default;

	public Vector3 Normal { get; } = default;

	public WeaponDescription Weapon { get; } = null;

	public byte SurfaceType { get; } = 0;

	public bool IsPlayerOwner { get; } = false;

	public bool EnableImpactPoint { get; } = false;

	public bool IsHitToPlayer { get; } = false;

	public bool IsHeadshot { get; } = false;

	public bool IsFirstShotInBurst { get; } = false;

	public LocationHit(PhysicsBodyId bodyId, Vector3 position, Vector3 normal, WeaponDescription weapon, byte surfaceType, bool isPlayerOwner, bool enableImpactPoint, bool isHitToPlayer, bool isHeadshot, bool isFirstShotInBurst)
	{
	}
}
