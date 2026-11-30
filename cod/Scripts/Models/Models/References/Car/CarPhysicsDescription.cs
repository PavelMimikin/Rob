using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarPhysicsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Vector3 _003CInertiaBoxShapeSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGravity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCenterOfMassBiasAlongZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCenterOfMassHeightOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDownForceCoefficient_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CInvMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLoad_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CGravityForce_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalInvInertiaTensorCol0_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalInvInertiaTensorCol1_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalInvInertiaTensorCol2_003Ek__BackingField;

		public Vector3 InertiaBoxShapeSize
		{
			[CompilerGenerated]
			get
			{
				return _003CInertiaBoxShapeSize_003Ek__BackingField;
			}
		}

		public float Mass
		{
			[CompilerGenerated]
			get
			{
				return _003CMass_003Ek__BackingField;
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

		public float CenterOfMassBiasAlongZ
		{
			[CompilerGenerated]
			get
			{
				return _003CCenterOfMassBiasAlongZ_003Ek__BackingField;
			}
		}

		public float CenterOfMassHeightOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CCenterOfMassHeightOffset_003Ek__BackingField;
			}
		}

		public float DownForceCoefficient
		{
			[CompilerGenerated]
			get
			{
				return _003CDownForceCoefficient_003Ek__BackingField;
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

		public float Load
		{
			[CompilerGenerated]
			get
			{
				return _003CLoad_003Ek__BackingField;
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

		public CarPhysicsDescription(string id, int index, Vector3 inertiaBoxShapeSize, float mass, float gravity, float centerOfMassBiasAlongZ, float centerOfMassHeightOffset, float downForceCoefficient)
			: base(null, 0)
		{
		}
	}
}
