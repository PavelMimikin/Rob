using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.Shapes.Compound;
using Models.References.Character;
using Models.References.Colliders;
using Models.References.Vehicle;

namespace Models.References.Car.CarTypes
{
	public class CarPhysics
	{
		[CompilerGenerated]
		private readonly float _003CWheelBaseLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWheelBaseWidth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWheelBaseOffsetZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInertiaBoxShapeSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLoad_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CGravityForce_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCenterOfMassBiasAlongZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCenterOfMassHeightOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDownForceCoefficient_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CInvMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalInvInertiaTensorCol0_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalInvInertiaTensorCol1_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalInvInertiaTensorCol2_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CCenterOfMassToPivotOffsetInLocalSpace_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPivotToCenterOfMassOffsetInLocalSpace_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CompoundShape _003CColliderShapeRelativeToCenterOfMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CompoundShape _003CColliderShapeRelativeToPivot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CBoundingBoxLocalPositionRelativeToCenterOfMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CBoundingBoxLocalPositionRelativeToPivot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CBoundingBoxSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBoundingSphereRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TransformHitBoxDescription _003CHitBox_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersDescription _003CGarageSlotColliders_003Ek__BackingField;

		public float WheelBaseLength
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelBaseLength_003Ek__BackingField;
			}
		}

		public float WheelBaseWidth
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelBaseWidth_003Ek__BackingField;
			}
		}

		public float WheelBaseOffsetZ
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelBaseOffsetZ_003Ek__BackingField;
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

		public float Mass
		{
			[CompilerGenerated]
			get
			{
				return _003CMass_003Ek__BackingField;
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

		public Vector3 CenterOfMassToPivotOffsetInLocalSpace
		{
			[CompilerGenerated]
			get
			{
				return _003CCenterOfMassToPivotOffsetInLocalSpace_003Ek__BackingField;
			}
		}

		public Vector3 PivotToCenterOfMassOffsetInLocalSpace
		{
			[CompilerGenerated]
			get
			{
				return _003CPivotToCenterOfMassOffsetInLocalSpace_003Ek__BackingField;
			}
		}

		public CompoundShape ColliderShapeRelativeToCenterOfMass
		{
			[CompilerGenerated]
			get
			{
				return _003CColliderShapeRelativeToCenterOfMass_003Ek__BackingField;
			}
		}

		public CompoundShape ColliderShapeRelativeToPivot
		{
			[CompilerGenerated]
			get
			{
				return _003CColliderShapeRelativeToPivot_003Ek__BackingField;
			}
		}

		public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass
		{
			[CompilerGenerated]
			get
			{
				return _003CBoundingBoxLocalPositionRelativeToCenterOfMass_003Ek__BackingField;
			}
		}

		public Vector3 BoundingBoxLocalPositionRelativeToPivot
		{
			[CompilerGenerated]
			get
			{
				return _003CBoundingBoxLocalPositionRelativeToPivot_003Ek__BackingField;
			}
		}

		public Vector3 BoundingBoxSize
		{
			[CompilerGenerated]
			get
			{
				return _003CBoundingBoxSize_003Ek__BackingField;
			}
		}

		public float BoundingSphereRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CBoundingSphereRadius_003Ek__BackingField;
			}
		}

		public TransformHitBoxDescription HitBox
		{
			[CompilerGenerated]
			get
			{
				return _003CHitBox_003Ek__BackingField;
			}
		}

		public CollidersDescription GarageSlotColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CGarageSlotColliders_003Ek__BackingField;
			}
		}

		public CarPhysics(CarWheelsBaseDescription wheelsBaseDescription, CarPhysicsDescription physicsDescription, VehicleCollidersDescription collidersDescription)
		{
		}

		private Vector3 CalculateCenterOfMassToPivotOffsetInLocalSpace()
		{
			return default(Vector3);
		}
	}
}
