using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class SkeletonHitBoxSphereDescription
	{
		[CompilerGenerated]
		private readonly int _003CHitType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CSurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBoneIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBoneDirectionOffset_003Ek__BackingField;

		public int HitType
		{
			[CompilerGenerated]
			get
			{
				return _003CHitType_003Ek__BackingField;
			}
		}

		public byte SurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CSurfaceType_003Ek__BackingField;
			}
		}

		public float Radius
		{
			[CompilerGenerated]
			get
			{
				return _003CRadius_003Ek__BackingField;
			}
		}

		public int BoneIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CBoneIndex_003Ek__BackingField;
			}
		}

		public float BoneDirectionOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CBoneDirectionOffset_003Ek__BackingField;
			}
		}

		public SkeletonHitBoxSphereDescription(int hitType, byte surfaceType, float radius, int boneIndex, float boneDirectionOffset)
		{
		}
	}
}
