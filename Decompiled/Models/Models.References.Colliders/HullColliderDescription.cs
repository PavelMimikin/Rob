using System.Numerics;
using References.Attributes;

namespace Models.References.Colliders;

[BinarySerializable]
public readonly struct HullColliderDescription(in Vector3 position, in Quaternion orientation, int hullDataIndex, int userType, byte surfaceType, int hitType, float restitution, float friction)
{
	public Vector3 Position { get; } = default;

	public Quaternion Orientation { get; } = default;

	public int HullDataIndex { get; } = 0;

	public int UserType { get; } = 0;

	public byte SurfaceType { get; } = 0;

	public int HitType { get; } = 0;

	public float Restitution { get; } = 0f;

	public float Friction { get; } = 0f;
}
