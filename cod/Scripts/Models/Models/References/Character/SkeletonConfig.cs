using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class SkeletonConfig
	{
		[CompilerGenerated]
		private readonly int _003CBonesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBoneDataSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBoneDataLocalPositionOrientationOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBoneDataModelOrientationOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBoneDataLengthOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int[] _003CBonesHierarchyData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBonesHierarchyMaxChildrenCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRootIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CLegsIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSpine2Index_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSpine3Index_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CNeckIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CHead1Index_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CHead2Index_003Ek__BackingField;

		public int BonesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CBonesCount_003Ek__BackingField;
			}
		}

		public int BoneDataSize
		{
			[CompilerGenerated]
			get
			{
				return _003CBoneDataSize_003Ek__BackingField;
			}
		}

		public int BoneDataLocalPositionOrientationOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CBoneDataLocalPositionOrientationOffset_003Ek__BackingField;
			}
		}

		public int BoneDataModelOrientationOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CBoneDataModelOrientationOffset_003Ek__BackingField;
			}
		}

		public int BoneDataLengthOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CBoneDataLengthOffset_003Ek__BackingField;
			}
		}

		public int[] BonesHierarchyData
		{
			[CompilerGenerated]
			get
			{
				return _003CBonesHierarchyData_003Ek__BackingField;
			}
		}

		public int BonesHierarchyMaxChildrenCount
		{
			[CompilerGenerated]
			get
			{
				return _003CBonesHierarchyMaxChildrenCount_003Ek__BackingField;
			}
		}

		public int RootIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CRootIndex_003Ek__BackingField;
			}
		}

		public int LegsIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CLegsIndex_003Ek__BackingField;
			}
		}

		public int Spine2Index
		{
			[CompilerGenerated]
			get
			{
				return _003CSpine2Index_003Ek__BackingField;
			}
		}

		public int Spine3Index
		{
			[CompilerGenerated]
			get
			{
				return _003CSpine3Index_003Ek__BackingField;
			}
		}

		public int NeckIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CNeckIndex_003Ek__BackingField;
			}
		}

		public int Head1Index
		{
			[CompilerGenerated]
			get
			{
				return _003CHead1Index_003Ek__BackingField;
			}
		}

		public int Head2Index
		{
			[CompilerGenerated]
			get
			{
				return _003CHead2Index_003Ek__BackingField;
			}
		}

		public SkeletonConfig(int bonesCount, int boneDataSize, int boneDataLocalPositionOrientationOffset, int boneDataModelOrientationOffset, int boneDataLengthOffset, int[] bonesHierarchyData, int bonesHierarchyMaxChildrenCount, int rootIndex, int legsIndex, int spine2Index, int spine3Index, int neckIndex, int head1Index, int head2Index)
		{
		}
	}
}
