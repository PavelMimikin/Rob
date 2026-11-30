using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.References.Character;

namespace Models.Models.Skeleton
{
	public class SkeletonModel
	{
		private SkeletonConfig _skeletonDescription;

		private float[] _bonesData;

		public SkeletonConfig Description
		{
			get
			{
				return null;
			}
		}

		public void SetSkeleton(SkeletonConfig skeletonDescription, [In][IsReadOnly] ref ReadOnlySpan<float> bonesData)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Quaternion GetLocalPositionOrientation(int boneIndex)
		{
			return default(Quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Quaternion GetModelOrientation(int boneIndex)
		{
			return default(Quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float GetLength(int boneIndex)
		{
			return 0f;
		}

		public void ChangeBoneModelOrientationWithoutHierarchyUpdate(int boneIndex, [In][IsReadOnly] ref Quaternion diff)
		{
		}

		public void ChangeBoneModelOrientation(int boneIndex, [In][IsReadOnly] ref Quaternion diff)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private Span<float> GetLocalPositionOrientationData(int boneIndex)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<float>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private Span<float> GetModelOrientationData(int boneIndex)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<float>);
		}

		public void GetBoneData(int boneIndex, out Quaternion localPositionOrientation, out Quaternion modelOrientation, out float length)
		{
			localPositionOrientation = default(Quaternion);
			modelOrientation = default(Quaternion);
			length = default(float);
		}

		public void GetBoneData(int boneIndex, Span<float> destination)
		{
		}

		public void GetBonesData(Span<float> destination)
		{
		}
	}
}
