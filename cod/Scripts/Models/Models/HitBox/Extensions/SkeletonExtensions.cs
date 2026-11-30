using System;
using Models.References.Character;

namespace Models.HitBox.Extensions
{
	public static class SkeletonExtensions
	{
		public static int GetHierarchy(SkeletonConfig skeletonDescription, int boneIndex, Span<int> bonesResult)
		{
			return 0;
		}

		public static int GetHierarchyWithParents(SkeletonConfig skeletonDescription, int boneIndex, int boneParent, Span<int> bonesResult, Span<int> parentsResult)
		{
			return 0;
		}

		public static int GetChildren(SkeletonConfig skeletonDescription, int boneIndex, Span<int> result)
		{
			return 0;
		}
	}
}
