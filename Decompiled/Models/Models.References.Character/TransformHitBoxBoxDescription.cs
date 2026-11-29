using System.Numerics;
using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class TransformHitBoxBoxDescription
{
	public int HitType { get; }

	public byte SurfaceType { get; }

	public float Width { get; }

	public float Height { get; }

	public float Length { get; }

	public Vector3 LocalPosition { get; }

	public Quaternion LocalOrientation { get; }

	public TransformHitBoxBoxDescription(int hitType, byte surfaceType, float width, float height, float length, in Vector3 localPosition, in Quaternion localOrientation)
	{
	}
}
