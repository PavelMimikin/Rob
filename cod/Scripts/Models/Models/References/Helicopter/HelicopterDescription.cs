using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.Collections;
using Models.Physics.Shapes.Compound;
using Models.References.Character;
using Models.References.Colliders;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Water;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter
{
	[BinarySerializable]
	public class HelicopterDescription : MyEnumItem
	{
		private sealed class HelicopterPhysics : IEquatable<HelicopterPhysics>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			private Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public Vector3 PivotToCenterOfMassOffsetInLocalSpace { get; set; }

			public Vector3 CenterOfMassToPivotOffsetInLocalSpace { get; set; }

			public Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace { get; set; }

			public IReadOnlyList<VehicleWheelDescription> Wheels { get; set; }

			public float Load { get; set; }

			public float EffectiveStaticModifierForForwardWheels { get; set; }

			public float EffectiveStaticModifierForBackwardWheels { get; set; }

			public float EffectiveStaticLoadOnForwardWheel { get; set; }

			public float EffectiveStaticLoadOnBackwardWheel { get; set; }

			public float EffectiveStaticMassOnForwardWheel { get; set; }

			public float EffectiveStaticMassOnBackwardWheel { get; set; }

			public CompoundShape ColliderShapeRelativeToCenterOfMass { get; set; }

			public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass { get; set; }

			public float BoundingSphereRadius { get; set; }

			public Vector3 MainRotorLocalPositionRelativeToCenterOfMass { get; set; }

			public float VerticalDistanceFromPivotToGroundInRest { get; set; }

			public float HeightFromGroundInRest { get; set; }

			public float VerticalLocalCenterFromGroundInRestRelativeToPivot { get; set; }

			public HelicopterPhysics(Vector3 PivotToCenterOfMassOffsetInLocalSpace, Vector3 CenterOfMassToPivotOffsetInLocalSpace, Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace, IReadOnlyList<VehicleWheelDescription> Wheels, float Load, float EffectiveStaticModifierForForwardWheels, float EffectiveStaticModifierForBackwardWheels, float EffectiveStaticLoadOnForwardWheel, float EffectiveStaticLoadOnBackwardWheel, float EffectiveStaticMassOnForwardWheel, float EffectiveStaticMassOnBackwardWheel, CompoundShape ColliderShapeRelativeToCenterOfMass, Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass, float BoundingSphereRadius, Vector3 MainRotorLocalPositionRelativeToCenterOfMass, float VerticalDistanceFromPivotToGroundInRest, float HeightFromGroundInRest, float VerticalLocalCenterFromGroundInRestRelativeToPivot)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(HelicopterPhysics left, HelicopterPhysics right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(HelicopterPhysics left, HelicopterPhysics right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(HelicopterPhysics other)
			{
				return false;
			}

			[CompilerGenerated]
			private HelicopterPhysics([System.Runtime.CompilerServices.Nullable(1)] HelicopterPhysics original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out Vector3 PivotToCenterOfMassOffsetInLocalSpace, out Vector3 CenterOfMassToPivotOffsetInLocalSpace, out Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace, out IReadOnlyList<VehicleWheelDescription> Wheels, out float Load, out float EffectiveStaticModifierForForwardWheels, out float EffectiveStaticModifierForBackwardWheels, out float EffectiveStaticLoadOnForwardWheel, out float EffectiveStaticLoadOnBackwardWheel, out float EffectiveStaticMassOnForwardWheel, out float EffectiveStaticMassOnBackwardWheel, out CompoundShape ColliderShapeRelativeToCenterOfMass, out Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass, out float BoundingSphereRadius, out Vector3 MainRotorLocalPositionRelativeToCenterOfMass, out float VerticalDistanceFromPivotToGroundInRest, out float HeightFromGroundInRest, out float VerticalLocalCenterFromGroundInRestRelativeToPivot)
			{
				PivotToCenterOfMassOffsetInLocalSpace = default(Vector3);
				CenterOfMassToPivotOffsetInLocalSpace = default(Vector3);
				CenterOfMassToWheelBaseCenterOffsetInLocalSpace = default(Vector3);
				Wheels = null;
				Load = default(float);
				EffectiveStaticModifierForForwardWheels = default(float);
				EffectiveStaticModifierForBackwardWheels = default(float);
				EffectiveStaticLoadOnForwardWheel = default(float);
				EffectiveStaticLoadOnBackwardWheel = default(float);
				EffectiveStaticMassOnForwardWheel = default(float);
				EffectiveStaticMassOnBackwardWheel = default(float);
				ColliderShapeRelativeToCenterOfMass = null;
				BoundingBoxLocalPositionRelativeToCenterOfMass = default(Vector3);
				BoundingSphereRadius = default(float);
				MainRotorLocalPositionRelativeToCenterOfMass = default(Vector3);
				VerticalDistanceFromPivotToGroundInRest = default(float);
				HeightFromGroundInRest = default(float);
				VerticalLocalCenterFromGroundInRestRelativeToPivot = default(float);
			}
		}

		[CompilerGenerated]
		private readonly Lazy<VehicleSeatsDescription> _003CSeatsDescriptionLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleCollidersDescription> _003CCollidersDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterRotorsDescription> _003CRotorsDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleEngineDescription> _003CEngineFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleInteractDescription> _003CInteractFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleSuspensionDescription> _003CSuspensionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterChassisDescription> _003CChassisFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleGroupType _003CGroupType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterSlotDescription> _003CHelicopterSlotFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CAvailableOnStart_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoinsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCompensationCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CImprisonmentYearsRequired_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterPhysicsDescription> _003CPhysicsDescriptionFunc_003Ek__BackingField;

		private readonly Lazy<HelicopterPhysics> _helicopterPhysics;

		[CompilerGenerated]
		private readonly Func<HelicopterHandlingDescription> _003CHandlingFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterWheelsBaseDescription> _003CWheelsBaseFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleDrownPointsDescription> _003CDrownPointsFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterInteractionPointsDescription> _003CInteractionPointsDescriptionFunc_003Ek__BackingField;

		public Lazy<VehicleSeatsDescription> SeatsDescriptionLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CSeatsDescriptionLazy_003Ek__BackingField;
			}
		}

		private VehicleSeatsDescription SeatsDescription
		{
			get
			{
				return null;
			}
		}

		public Func<VehicleCollidersDescription> CollidersDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCollidersDescriptionFunc_003Ek__BackingField;
			}
		}

		public VehicleCollidersDescription CollidersDescription
		{
			get
			{
				return null;
			}
		}

		public Func<HelicopterRotorsDescription> RotorsDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRotorsDescriptionFunc_003Ek__BackingField;
			}
		}

		public HelicopterRotorsDescription RotorsDescription
		{
			get
			{
				return null;
			}
		}

		public Func<VehicleEngineDescription> EngineFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineFunc_003Ek__BackingField;
			}
		}

		public VehicleEngineDescription Engine
		{
			get
			{
				return null;
			}
		}

		public Func<VehicleInteractDescription> InteractFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractFunc_003Ek__BackingField;
			}
		}

		public VehicleInteractDescription Interact
		{
			get
			{
				return null;
			}
		}

		public Func<VehicleSuspensionDescription> SuspensionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionFunc_003Ek__BackingField;
			}
		}

		public VehicleSuspensionDescription Suspension
		{
			get
			{
				return null;
			}
		}

		public Func<HelicopterChassisDescription> ChassisFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CChassisFunc_003Ek__BackingField;
			}
		}

		public HelicopterChassisDescription Chassis
		{
			get
			{
				return null;
			}
		}

		public CollidersDescription GarageSlotColliders
		{
			get
			{
				return null;
			}
		}

		public VehicleGroupType GroupType
		{
			[CompilerGenerated]
			get
			{
				return _003CGroupType_003Ek__BackingField;
			}
		}

		public Func<HelicopterSlotDescription> HelicopterSlotFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterSlotFunc_003Ek__BackingField;
			}
		}

		public HelicopterSlotDescription HelicopterSlot
		{
			get
			{
				return null;
			}
		}

		public bool AvailableOnStart
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableOnStart_003Ek__BackingField;
			}
		}

		public int CryptoCoinsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPrice_003Ek__BackingField;
			}
		}

		public int CompensationCryptoCoins
		{
			[CompilerGenerated]
			get
			{
				return _003CCompensationCryptoCoins_003Ek__BackingField;
			}
		}

		public int ImprisonmentYearsRequired
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYearsRequired_003Ek__BackingField;
			}
		}

		public bool IsHidden
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHidden_003Ek__BackingField;
			}
		}

		public bool HasSkinPrice
		{
			get
			{
				return false;
			}
		}

		[TupleElementNames(new string[] { "cryptoCoinsPrice", "imprisonmentYearsRequired" })]
		public ValueTuple<int, int> BuyParams
		{
			get
			{
				return default(ValueTuple<int, int>);
			}
		}

		public Func<HelicopterPhysicsDescription> PhysicsDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsDescriptionFunc_003Ek__BackingField;
			}
		}

		public HelicopterPhysicsDescription PhysicsDescription
		{
			get
			{
				return null;
			}
		}

		public float InvMass
		{
			get
			{
				return 0f;
			}
		}

		public Vector3 LocalInvInertiaTensorCol0
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 LocalInvInertiaTensorCol1
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 LocalInvInertiaTensorCol2
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 InertiaBoxShapeSize
		{
			get
			{
				return default(Vector3);
			}
		}

		private HelicopterPhysics HP
		{
			get
			{
				return null;
			}
		}

		public float Load
		{
			get
			{
				return 0f;
			}
		}

		public CompoundShape ColliderShapeRelativeToCenterOfMass
		{
			get
			{
				return null;
			}
		}

		public CompoundShape ColliderShapeRelativeToPivot
		{
			get
			{
				return null;
			}
		}

		public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 BoundingBoxLocalPositionRelativeToPivot
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 BoundingBoxSize
		{
			get
			{
				return default(Vector3);
			}
		}

		public float BoundingSphereRadius
		{
			get
			{
				return 0f;
			}
		}

		public float EffectiveStaticModifierForForwardWheels
		{
			get
			{
				return 0f;
			}
		}

		public float EffectiveStaticModifierForBackwardWheels
		{
			get
			{
				return 0f;
			}
		}

		public float EffectiveStaticLoadOnForwardWheel
		{
			get
			{
				return 0f;
			}
		}

		public float EffectiveStaticLoadOnBackwardWheel
		{
			get
			{
				return 0f;
			}
		}

		public float EffectiveStaticMassOnForwardWheel
		{
			get
			{
				return 0f;
			}
		}

		public float EffectiveStaticMassOnBackwardWheel
		{
			get
			{
				return 0f;
			}
		}

		public VehicleSeatTypeDescription SeatsType
		{
			get
			{
				return null;
			}
		}

		public ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Seats
		{
			get
			{
				return null;
			}
		}

		public VehicleSeatSlotDescription DriverSlot
		{
			get
			{
				return null;
			}
		}

		public TransformHitBoxDescription HitBox
		{
			get
			{
				return null;
			}
		}

		public Vector3 CenterOfMassToPivotOffsetInLocalSpace
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 PivotToCenterOfMassOffsetInLocalSpace
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 MainRotorLocalPositionRelativeToCenterOfMass
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 MainRotorLocalPositionRelativeToPivot
		{
			get
			{
				return default(Vector3);
			}
		}

		public float Gravity
		{
			get
			{
				return 0f;
			}
		}

		public Vector3 GravityForce
		{
			get
			{
				return default(Vector3);
			}
		}

		public float MaxLinearVelocity
		{
			get
			{
				return 0f;
			}
		}

		public Func<HelicopterHandlingDescription> HandlingFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlingFunc_003Ek__BackingField;
			}
		}

		public HelicopterHandlingDescription Handling
		{
			get
			{
				return null;
			}
		}

		public Func<HelicopterWheelsBaseDescription> WheelsBaseFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelsBaseFunc_003Ek__BackingField;
			}
		}

		public HelicopterWheelsBaseDescription WheelsBase
		{
			get
			{
				return null;
			}
		}

		public Func<VehicleDrownPointsDescription> DrownPointsFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDrownPointsFunc_003Ek__BackingField;
			}
		}

		public VehicleDrownPointsDescription DrownPoints
		{
			get
			{
				return null;
			}
		}

		public Func<HelicopterInteractionPointsDescription> InteractionPointsDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractionPointsDescriptionFunc_003Ek__BackingField;
			}
		}

		public HelicopterInteractionPointsDescription InteractionPointsDescription
		{
			get
			{
				return null;
			}
		}

		public bool HasTrunk
		{
			get
			{
				return false;
			}
		}

		public Vector3 TrunkLocalPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public float VerticalDistanceFromPivotToGroundInRest
		{
			get
			{
				return 0f;
			}
		}

		public float HeightFromGroundInRest
		{
			get
			{
				return 0f;
			}
		}

		public float VerticalLocalCenterFromGroundInRestRelativeToPivot
		{
			get
			{
				return 0f;
			}
		}

		public bool CanRefillCopAmmo
		{
			get
			{
				return false;
			}
		}

		public IReadOnlyList<VehicleWheelDescription> Wheels
		{
			get
			{
				return null;
			}
		}

		public VehicleWheelDescription FlWheel
		{
			get
			{
				return null;
			}
		}

		public VehicleWheelDescription FrWheel
		{
			get
			{
				return null;
			}
		}

		public VehicleWheelDescription BlWheel
		{
			get
			{
				return null;
			}
		}

		public VehicleWheelDescription BrWheel
		{
			get
			{
				return null;
			}
		}

		public HelicopterDescription(string id, int index, Lazy<VehicleSeatsDescription> seatsDescriptionLazy, Func<VehicleCollidersDescription> collidersDescriptionFunc, Func<HelicopterRotorsDescription> rotorsDescriptionFunc, Func<HelicopterPhysicsDescription> physicsDescriptionFunc, Func<VehicleInteractDescription> interactFunc, VehicleGroupType groupType, Func<HelicopterHandlingDescription> handlingFunc, Func<HelicopterSlotDescription> helicopterSlotFunc, bool availableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, Func<HelicopterWheelsBaseDescription> wheelsBaseFunc, Func<VehicleSuspensionDescription> suspensionFunc, Func<HelicopterChassisDescription> chassisFunc, Func<HelicopterInteractionPointsDescription> interactionPointsDescriptionFunc, Func<VehicleDrownPointsDescription> drownPointsFunc, bool isHidden, Func<VehicleEngineDescription> engineFunc, int compensationCryptoCoins = 0)
			: base(null, 0)
		{
		}

		private Vector3 CalculatePivotToCenterOfMassOffsetInLocalSpace(HelicopterPhysicsDescription physicsDescription, HelicopterRotorsDescription rotorsDescription)
		{
			return default(Vector3);
		}

		private HelicopterPhysics CalculateHelicopterPhysics()
		{
			return null;
		}
	}
}
