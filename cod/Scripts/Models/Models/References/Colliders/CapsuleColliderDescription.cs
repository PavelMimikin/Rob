using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using References.Attributes;

namespace Models.References.Colliders
{
	[IsReadOnly]
	[BinarySerializable]
	public struct CapsuleColliderDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CUserType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CSurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CHitType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRestitution_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFriction_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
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

		public float Radius
		{
			[CompilerGenerated]
			get
			{
				return _003CRadius_003Ek__BackingField;
			}
		}

		public int UserType
		{
			[CompilerGenerated]
			get
			{
				return _003CUserType_003Ek__BackingField;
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

		public float Restitution
		{
			[CompilerGenerated]
			get
			{
				return _003CRestitution_003Ek__BackingField;
			}
		}

		public float Friction
		{
			[CompilerGenerated]
			get
			{
				return _003CFriction_003Ek__BackingField;
			}
		}

		public CapsuleColliderDescription([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float length, float radius, int userType, byte surfaceType, int hitType, float restitution, float friction)
		{
			_003CPosition_003Ek__BackingField = default(Vector3);
			_003COrientation_003Ek__BackingField = default(Quaternion);
			_003CLength_003Ek__BackingField = 0f;
			_003CRadius_003Ek__BackingField = 0f;
			_003CUserType_003Ek__BackingField = 0;
			_003CSurfaceType_003Ek__BackingField = 0;
			_003CHitType_003Ek__BackingField = 0;
			_003CRestitution_003Ek__BackingField = 0f;
			_003CFriction_003Ek__BackingField = 0f;
		}
	}
}
