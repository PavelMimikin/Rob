using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class SkeletonHitBoxSphereDescription
{
	public int HitType { get; }

	public byte SurfaceType { get; }

	public float Radius { get; }

	public int BoneIndex { get; }

	public float BoneDirectionOffset { get; }

	public SkeletonHitBoxSphereDescription(int hitType, byte surfaceType, float radius, int boneIndex, float boneDirectionOffset)
	{
	}
}
