using System.Numerics;
using References.Attributes;

namespace Models.References.Colliders;

[BinarySerializable]
public readonly struct TriangleColliderDescription(in Vector3 positionA, in Vector3 positionB, in Vector3 positionC, int userType, byte surfaceType, int hitType, float restitution, float friction)
{
	public Vector3 PositionA { get; } = default;

	public Vector3 PositionB { get; } = default;

	public Vector3 PositionC { get; } = default;

	public int UserType { get; } = 0;

	public byte SurfaceType { get; } = 0;

	public int HitType { get; } = 0;

	public float Restitution { get; } = 0f;

	public float Friction { get; } = 0f;
}
