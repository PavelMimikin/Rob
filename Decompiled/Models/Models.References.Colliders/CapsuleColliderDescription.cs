using System.Numerics;
using References.Attributes;

namespace Models.References.Colliders;

[BinarySerializable]
public readonly struct CapsuleColliderDescription(in Vector3 position, in Quaternion orientation, float length, float radius, int userType, byte surfaceType, int hitType, float restitution, float friction)
{
	public Vector3 Position { get; } = default;

	public Quaternion Orientation { get; } = default;

	public float Length { get; } = 0f;

	public float Radius { get; } = 0f;

	public int UserType { get; } = 0;

	public byte SurfaceType { get; } = 0;

	public int HitType { get; } = 0;

	public float Restitution { get; } = 0f;

	public float Friction { get; } = 0f;
}
