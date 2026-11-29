using System.Numerics;
using Models.Models.Skeleton;
using UnityEngine;

namespace Utils.PlayerSkeletonDebugRenderer;

public class PlayerSkeletonDebugRenderer : IPlayerSkeletonDebugRenderer
{
	public void OnDrawGizmosPlayerSkeleton(SkeletonModel skeletonModel, in Vector3 worldPosition, in Quaternion worldOrientation)
	{
	}

	private void RenderSkeleton(in Vector3 parentPosition, in Quaternion worldOrientation, in Quaternion parentWorldOrientation, SkeletonModel skeletonModel, int index, float boneWidth, Color[] colors, int colorIndex)
	{
	}

	void IPlayerSkeletonDebugRenderer.OnDrawGizmosPlayerSkeleton(SkeletonModel skeletonModel, in Vector3 worldPosition, in Quaternion worldOrientation)
	{
	}
}
