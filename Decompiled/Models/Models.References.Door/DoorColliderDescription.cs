using System.Numerics;
using References.Attributes;

namespace Models.References.Door;

[BinarySerializable]
public class DoorColliderDescription
{
	public int UserType { get; }

	public float Width { get; }

	public float Height { get; }

	public float Length { get; }

	public Vector3 LocalPosition { get; }

	public Quaternion LocalRotation { get; }

	public byte SurfaceType { get; }

	public int HitType { get; }

	public DoorColliderDescription(int userType, float width, float height, float length, Vector3 localPosition, Quaternion localRotation, byte surfaceType, int hitType)
	{
	}
}
