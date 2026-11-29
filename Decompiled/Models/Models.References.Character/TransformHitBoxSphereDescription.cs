using System.Numerics;
using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class TransformHitBoxSphereDescription
{
	public int HitType { get; }

	public byte SurfaceType { get; }

	public float Radius { get; }

	public Vector3 LocalPosition { get; }

	public Quaternion LocalOrientation { get; }

	public TransformHitBoxSphereDescription(int hitType, byte surfaceType, float radius, in Vector3 localPosition, in Quaternion localOrientation)
	{
	}
}
