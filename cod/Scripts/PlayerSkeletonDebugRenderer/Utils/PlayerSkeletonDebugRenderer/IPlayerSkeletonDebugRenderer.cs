using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.Skeleton;

namespace Utils.PlayerSkeletonDebugRenderer
{
	public interface IPlayerSkeletonDebugRenderer
	{
		void OnDrawGizmosPlayerSkeleton(SkeletonModel skeletonModel, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation);
	}
}
