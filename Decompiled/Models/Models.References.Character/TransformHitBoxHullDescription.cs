using System.Numerics;
using Models.References.Physics;
using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class TransformHitBoxHullDescription
{
	public int HitType { get; }

	public byte SurfaceType { get; }

	public PhysicsHullShapesDescription HullDef { get; }

	public Vector3 LocalPosition { get; }

	public Quaternion LocalOrientation { get; }

	public TransformHitBoxHullDescription(int hitType, byte surfaceType, PhysicsHullShapesDescription hullDef, in Vector3 localPosition, in Quaternion localOrientation)
	{
	}
}
