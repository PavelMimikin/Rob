using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;

namespace Models.Models.ShotResultModel
{
	[IsReadOnly]
	public struct ShotResult
	{
		[CompilerGenerated]
		private readonly bool _003CHasContact_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsBodyId _003CContactBodyId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CContactRigidBodyPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CContactPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CContactNormal_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CShotDirection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CHitType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CSurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CDistanceCheck_003Ek__BackingField;

		public bool HasContact
		{
			[CompilerGenerated]
			get
			{
				return _003CHasContact_003Ek__BackingField;
			}
		}

		public PhysicsBodyId ContactBodyId
		{
			[CompilerGenerated]
			get
			{
				return _003CContactBodyId_003Ek__BackingField;
			}
		}

		public Vector3 ContactRigidBodyPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CContactRigidBodyPosition_003Ek__BackingField;
			}
		}

		public Vector3 ContactPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CContactPosition_003Ek__BackingField;
			}
		}

		public Vector3 ContactNormal
		{
			[CompilerGenerated]
			get
			{
				return _003CContactNormal_003Ek__BackingField;
			}
		}

		public Vector3 ShotDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CShotDirection_003Ek__BackingField;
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

		public byte SurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CSurfaceType_003Ek__BackingField;
			}
		}

		public bool DistanceCheck
		{
			[CompilerGenerated]
			get
			{
				return _003CDistanceCheck_003Ek__BackingField;
			}
		}

		public ShotResult(bool hasContact, PhysicsBodyId contactBodyId, Vector3 contactPosition, Vector3 contactRigidBodyPosition, Vector3 contactNormal, Vector3 shotDirection, int hitType, byte surfaceType, bool distanceCheck)
		{
			_003CHasContact_003Ek__BackingField = false;
			_003CContactBodyId_003Ek__BackingField = default(PhysicsBodyId);
			_003CContactRigidBodyPosition_003Ek__BackingField = default(Vector3);
			_003CContactPosition_003Ek__BackingField = default(Vector3);
			_003CContactNormal_003Ek__BackingField = default(Vector3);
			_003CShotDirection_003Ek__BackingField = default(Vector3);
			_003CHitType_003Ek__BackingField = 0;
			_003CSurfaceType_003Ek__BackingField = 0;
			_003CDistanceCheck_003Ek__BackingField = false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
