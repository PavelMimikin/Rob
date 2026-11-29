using System.Numerics;
using Models.Models.Skeleton;

namespace Utils.PlayerSkeletonDebugRenderer;

public interface IPlayerSkeletonDebugRenderer
{
	void OnDrawGizmosPlayerSkeleton(SkeletonModel skeletonModel, in Vector3 worldPosition, in Quaternion worldOrientation);
}
