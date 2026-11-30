using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using References.Attributes;

namespace Models.References.Colliders
{
	[IsReadOnly]
	[BinarySerializable]
	public struct TriangleColliderDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPositionA_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPositionB_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPositionC_003Ek__BackingField;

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

		public Vector3 PositionA
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionA_003Ek__BackingField;
			}
		}

		public Vector3 PositionB
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionB_003Ek__BackingField;
			}
		}

		public Vector3 PositionC
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionC_003Ek__BackingField;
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

		public TriangleColliderDescription([In][IsReadOnly] ref Vector3 positionA, [In][IsReadOnly] ref Vector3 positionB, [In][IsReadOnly] ref Vector3 positionC, int userType, byte surfaceType, int hitType, float restitution, float friction)
		{
			_003CPositionA_003Ek__BackingField = default(Vector3);
			_003CPositionB_003Ek__BackingField = default(Vector3);
			_003CPositionC_003Ek__BackingField = default(Vector3);
			_003CUserType_003Ek__BackingField = 0;
			_003CSurfaceType_003Ek__BackingField = 0;
			_003CHitType_003Ek__BackingField = 0;
			_003CRestitution_003Ek__BackingField = 0f;
			_003CFriction_003Ek__BackingField = 0f;
		}
	}
}
