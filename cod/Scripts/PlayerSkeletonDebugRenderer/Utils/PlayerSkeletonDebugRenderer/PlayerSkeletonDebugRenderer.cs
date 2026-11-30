using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.Skeleton;
using UnityEngine;

namespace Utils.PlayerSkeletonDebugRenderer
{
	public class PlayerSkeletonDebugRenderer : IPlayerSkeletonDebugRenderer
	{
		public void OnDrawGizmosPlayerSkeleton(SkeletonModel skeletonModel, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation)
		{
		}

		private void RenderSkeleton([In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion worldOrientation, [In][IsReadOnly] ref Quaternion parentWorldOrientation, SkeletonModel skeletonModel, int index, float boneWidth, Color[] colors, int colorIndex)
		{
		}

		void IPlayerSkeletonDebugRenderer.OnDrawGizmosPlayerSkeleton(SkeletonModel skeletonModel, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation)
		{
		}
	}
}
