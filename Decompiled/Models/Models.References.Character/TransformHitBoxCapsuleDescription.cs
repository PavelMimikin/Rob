using System.Numerics;
using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class TransformHitBoxCapsuleDescription
{
	public int HitType { get; }

	public byte SurfaceType { get; }

	public float Radius { get; }

	public float Length { get; }

	public Vector3 LocalPosition { get; }

	public Quaternion LocalOrientation { get; }

	public TransformHitBoxCapsuleDescription(int hitType, byte surfaceType, float radius, float length, in Vector3 localPosition, in Quaternion localOrientation)
	{
	}
}
