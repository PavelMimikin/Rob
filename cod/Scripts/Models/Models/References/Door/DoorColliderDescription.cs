using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Door
{
	[BinarySerializable]
	public class DoorColliderDescription
	{
		[CompilerGenerated]
		private readonly int _003CUserType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWidth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CHeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003CLocalRotation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CSurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CHitType_003Ek__BackingField;

		public int UserType
		{
			[CompilerGenerated]
			get
			{
				return _003CUserType_003Ek__BackingField;
			}
		}

		public float Width
		{
			[CompilerGenerated]
			get
			{
				return _003CWidth_003Ek__BackingField;
			}
		}

		public float Height
		{
			[CompilerGenerated]
			get
			{
				return _003CHeight_003Ek__BackingField;
			}
		}

		public float Length
		{
			[CompilerGenerated]
			get
			{
				return _003CLength_003Ek__BackingField;
			}
		}

		public Vector3 LocalPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalPosition_003Ek__BackingField;
			}
		}

		public Quaternion LocalRotation
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalRotation_003Ek__BackingField;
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

		public int HitType
		{
			[CompilerGenerated]
			get
			{
				return _003CHitType_003Ek__BackingField;
			}
		}

		public DoorColliderDescription(int userType, float width, float height, float length, Vector3 localPosition, Quaternion localRotation, byte surfaceType, int hitType)
		{
		}
	}
}
