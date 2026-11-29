using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class SkeletonConfig
{
	public int BonesCount { get; }

	public int BoneDataSize { get; }

	public int BoneDataLocalPositionOrientationOffset { get; }

	public int BoneDataModelOrientationOffset { get; }

	public int BoneDataLengthOffset { get; }

	public int[] BonesHierarchyData { get; }

	public int BonesHierarchyMaxChildrenCount { get; }

	public int RootIndex { get; }

	public int LegsIndex { get; }

	public int Spine2Index { get; }

	public int Spine3Index { get; }

	public int NeckIndex { get; }

	public int Head1Index { get; }

	public int Head2Index { get; }

	public SkeletonConfig(int bonesCount, int boneDataSize, int boneDataLocalPositionOrientationOffset, int boneDataModelOrientationOffset, int boneDataLengthOffset, int[] bonesHierarchyData, int bonesHierarchyMaxChildrenCount, int rootIndex, int legsIndex, int spine2Index, int spine3Index, int neckIndex, int head1Index, int head2Index)
	{
	}
}
