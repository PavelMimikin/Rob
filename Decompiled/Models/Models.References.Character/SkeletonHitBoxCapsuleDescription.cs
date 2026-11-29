using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class SkeletonHitBoxCapsuleDescription
{
	public int HitType { get; }

	public byte SurfaceType { get; }

	public float Radius { get; }

	public float Length { get; }

	public int BoneIndex { get; }

	public float BoneDirectionOffset { get; }

	public SkeletonHitBoxCapsuleDescription(int hitType, byte surfaceType, float radius, float length, int boneIndex, float boneDirectionOffset)
	{
	}
}
