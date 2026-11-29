using System;
using System.Numerics;
using Models.References.BreakableCollider;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Door;

[BinarySerializable]
public class DoorBreakableColliderDescription : MyEnumItem
{
	public int UserType { get; }

	public float Width { get; }

	public float Height { get; }

	public float Length { get; }

	public Vector3 LocalPosition { get; }

	public Quaternion LocalRotation { get; }

	public Func<BreakableColliderDescription> BreakableColliderFunc { get; }

	public BreakableColliderDescription BreakableCollider => null;

	public DoorBreakableColliderDescription(string id, int index, int userType, float width, float height, float length, Vector3 localPosition, Quaternion localRotation, Func<BreakableColliderDescription> breakableColliderFunc)
		: base(null, 0)
	{
	}
}
