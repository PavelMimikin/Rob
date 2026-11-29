using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class TransformHitBoxDescription
{
	public TransformHitBoxSphereDescription[] Spheres { get; }

	public TransformHitBoxCapsuleDescription[] Capsules { get; }

	public TransformHitBoxBoxDescription[] Boxes { get; }

	public TransformHitBoxHullDescription[] Hulls { get; }

	public int SpheresCount => 0;

	public int CapsulesCount => 0;

	public int BoxesCount => 0;

	public int HullsCount => 0;

	public TransformHitBoxDescription(TransformHitBoxSphereDescription[] spheres, TransformHitBoxCapsuleDescription[] capsules, TransformHitBoxBoxDescription[] boxes, TransformHitBoxHullDescription[] hulls)
	{
	}

	public TransformHitBoxSphereDescription GetSphere(int index)
	{
		return null;
	}

	public TransformHitBoxCapsuleDescription GetCapsule(int index)
	{
		return null;
	}

	public TransformHitBoxBoxDescription GetBox(int index)
	{
		return null;
	}

	public TransformHitBoxHullDescription GetHull(int index)
	{
		return null;
	}
}
