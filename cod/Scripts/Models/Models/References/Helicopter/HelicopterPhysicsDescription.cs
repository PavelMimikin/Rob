using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter
{
	[BinarySerializable]
	public class HelicopterPhysicsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CInvMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInertiaBoxShapeSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalInvInertiaTensorCol0_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalInvInertiaTensorCol1_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalInvInertiaTensorCol2_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCenterOfMassOffsetY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGravity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CGravityForce_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxLinearVelocity_003Ek__BackingField;

		public float Mass
		{
			[CompilerGenerated]
			get
			{
				return _003CMass_003Ek__BackingField;
			}
		}

		public float InvMass
		{
			[CompilerGenerated]
			get
			{
				return _003CInvMass_003Ek__BackingField;
			}
		}

		public Vector3 InertiaBoxShapeSize
		{
			[CompilerGenerated]
			get
			{
				return _003CInertiaBoxShapeSize_003Ek__BackingField;
			}
		}

		public Vector3 LocalInvInertiaTensorCol0
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalInvInertiaTensorCol0_003Ek__BackingField;
			}
		}

		public Vector3 LocalInvInertiaTensorCol1
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalInvInertiaTensorCol1_003Ek__BackingField;
			}
		}

		public Vector3 LocalInvInertiaTensorCol2
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalInvInertiaTensorCol2_003Ek__BackingField;
			}
		}

		public float CenterOfMassOffsetY
		{
			[CompilerGenerated]
			get
			{
				return _003CCenterOfMassOffsetY_003Ek__BackingField;
			}
		}

		public float Gravity
		{
			[CompilerGenerated]
			get
			{
				return _003CGravity_003Ek__BackingField;
			}
		}

		public Vector3 GravityForce
		{
			[CompilerGenerated]
			get
			{
				return _003CGravityForce_003Ek__BackingField;
			}
		}

		public float MaxLinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxLinearVelocity_003Ek__BackingField;
			}
		}

		public HelicopterPhysicsDescription(string id, int index, float mass, Vector3 inertiaBoxShapeSize, float centerOfMassOffsetY, float gravity, float maxLinearVelocity)
			: base(null, 0)
		{
		}
	}
}
