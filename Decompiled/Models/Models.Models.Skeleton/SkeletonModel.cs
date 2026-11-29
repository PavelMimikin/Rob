using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Character;

namespace Models.Models.Skeleton;

public class SkeletonModel
{
	private SkeletonConfig _skeletonDescription;

	private float[] _bonesData;

	public SkeletonConfig Description => null;

	public void SetSkeleton(SkeletonConfig skeletonDescription, in ReadOnlySpan<float> bonesData)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Quaternion GetLocalPositionOrientation(int boneIndex)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Quaternion GetModelOrientation(int boneIndex)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public float GetLength(int boneIndex)
	{
		return 0f;
	}

	public void ChangeBoneModelOrientationWithoutHierarchyUpdate(int boneIndex, in Quaternion diff)
	{
	}

	public void ChangeBoneModelOrientation(int boneIndex, in Quaternion diff)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private Span<float> GetLocalPositionOrientationData(int boneIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private Span<float> GetModelOrientationData(int boneIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void GetBoneData(int boneIndex, out Quaternion localPositionOrientation, out Quaternion modelOrientation, out float length)
	{
		localPositionOrientation = default;
		modelOrientation = default;
		length = default;
	}

	public void GetBoneData(int boneIndex, Span<float> destination)
	{
	}

	public void GetBonesData(Span<float> destination)
	{
	}
}
