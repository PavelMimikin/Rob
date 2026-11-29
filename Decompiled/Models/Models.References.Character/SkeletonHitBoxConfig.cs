using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class SkeletonHitBoxConfig
{
	public SkeletonHitBoxSphereDescription[] Spheres { get; }

	public SkeletonHitBoxCapsuleDescription[] Capsules { get; }

	public int SpheresCount => 0;

	public int CapsulesCount => 0;

	public SkeletonHitBoxConfig(SkeletonHitBoxSphereDescription[] spheres, SkeletonHitBoxCapsuleDescription[] capsules)
	{
	}

	public SkeletonHitBoxSphereDescription GetSphere(int index)
	{
		return null;
	}

	public SkeletonHitBoxCapsuleDescription GetCapsule(int index)
	{
		return null;
	}
}
