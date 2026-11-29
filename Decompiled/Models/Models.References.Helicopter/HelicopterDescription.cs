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

namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterDescription : MyEnumItem
{
	private sealed record HelicopterPhysics(Vector3 PivotToCenterOfMassOffsetInLocalSpace, Vector3 CenterOfMassToPivotOffsetInLocalSpace, Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace, IReadOnlyList<VehicleWheelDescription> Wheels, float Load, float EffectiveStaticModifierForForwardWheels, float EffectiveStaticModifierForBackwardWheels, float EffectiveStaticLoadOnForwardWheel, float EffectiveStaticLoadOnBackwardWheel, float EffectiveStaticMassOnForwardWheel, float EffectiveStaticMassOnBackwardWheel, CompoundShape ColliderShapeRelativeToCenterOfMass, Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass, float BoundingSphereRadius, Vector3 MainRotorLocalPositionRelativeToCenterOfMass, float VerticalDistanceFromPivotToGroundInRest, float HeightFromGroundInRest, float VerticalLocalCenterFromGroundInRestRelativeToPivot)
	{
		[CompilerGenerated]
		private Type EqualityContract
		{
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

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public bool Equals(HelicopterPhysics? other)
		{
			return false;
		}

		[CompilerGenerated]
		private HelicopterPhysics(HelicopterPhysics original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector3 PivotToCenterOfMassOffsetInLocalSpace, out Vector3 CenterOfMassToPivotOffsetInLocalSpace, out Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace, out IReadOnlyList<VehicleWheelDescription> Wheels, out float Load, out float EffectiveStaticModifierForForwardWheels, out float EffectiveStaticModifierForBackwardWheels, out float EffectiveStaticLoadOnForwardWheel, out float EffectiveStaticLoadOnBackwardWheel, out float EffectiveStaticMassOnForwardWheel, out float EffectiveStaticMassOnBackwardWheel, out CompoundShape ColliderShapeRelativeToCenterOfMass, out Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass, out float BoundingSphereRadius, out Vector3 MainRotorLocalPositionRelativeToCenterOfMass, out float VerticalDistanceFromPivotToGroundInRest, out float HeightFromGroundInRest, out float VerticalLocalCenterFromGroundInRestRelativeToPivot)
		{
			PivotToCenterOfMassOffsetInLocalSpace = default;
			CenterOfMassToPivotOffsetInLocalSpace = default;
			CenterOfMassToWheelBaseCenterOffsetInLocalSpace = default;
			Wheels = null;
			Load = default;
			EffectiveStaticModifierForForwardWheels = default;
			EffectiveStaticModifierForBackwardWheels = default;
			EffectiveStaticLoadOnForwardWheel = default;
			EffectiveStaticLoadOnBackwardWheel = default;
			EffectiveStaticMassOnForwardWheel = default;
			EffectiveStaticMassOnBackwardWheel = default;
			ColliderShapeRelativeToCenterOfMass = null;
			BoundingBoxLocalPositionRelativeToCenterOfMass = default;
			BoundingSphereRadius = default;
			MainRotorLocalPositionRelativeToCenterOfMass = default;
			VerticalDistanceFromPivotToGroundInRest = default;
			HeightFromGroundInRest = default;
			VerticalLocalCenterFromGroundInRestRelativeToPivot = default;
		}
	}

	private readonly Lazy<HelicopterPhysics> _helicopterPhysics;

	public Lazy<VehicleSeatsDescription> SeatsDescriptionLazy { get; }

	private VehicleSeatsDescription SeatsDescription => null;

	public Func<VehicleCollidersDescription> CollidersDescriptionFunc { get; }

	public VehicleCollidersDescription CollidersDescription => null;

	public Func<HelicopterRotorsDescription> RotorsDescriptionFunc { get; }

	public HelicopterRotorsDescription RotorsDescription => null;

	public Func<VehicleEngineDescription> EngineFunc { get; }

	public VehicleEngineDescription Engine => null;

	public Func<VehicleInteractDescription> InteractFunc { get; }

	public VehicleInteractDescription Interact => null;

	public Func<VehicleSuspensionDescription> SuspensionFunc { get; }

	public VehicleSuspensionDescription Suspension => null;

	public Func<HelicopterChassisDescription> ChassisFunc { get; }

	public HelicopterChassisDescription Chassis => null;

	public CollidersDescription GarageSlotColliders => null;

	public VehicleGroupType GroupType { get; }

	public Func<HelicopterSlotDescription> HelicopterSlotFunc { get; }

	public HelicopterSlotDescription HelicopterSlot => null;

	public bool AvailableOnStart { get; }

	public int CryptoCoinsPrice { get; }

	public int CompensationCryptoCoins { get; }

	public int ImprisonmentYearsRequired { get; }

	public bool IsHidden { get; }

	public bool HasSkinPrice => false;

	public (int cryptoCoinsPrice, int imprisonmentYearsRequired) BuyParams => default;

	public Func<HelicopterPhysicsDescription> PhysicsDescriptionFunc { get; }

	public HelicopterPhysicsDescription PhysicsDescription => null;

	public float InvMass => 0f;

	public Vector3 LocalInvInertiaTensorCol0 => default;

	public Vector3 LocalInvInertiaTensorCol1 => default;

	public Vector3 LocalInvInertiaTensorCol2 => default;

	public Vector3 InertiaBoxShapeSize => default;

	private HelicopterPhysics HP => null;

	public float Load => 0f;

	public CompoundShape ColliderShapeRelativeToCenterOfMass => null;

	public CompoundShape ColliderShapeRelativeToPivot => null;

	public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass => default;

	public Vector3 BoundingBoxLocalPositionRelativeToPivot => default;

	public Vector3 BoundingBoxSize => default;

	public float BoundingSphereRadius => 0f;

	public float EffectiveStaticModifierForForwardWheels => 0f;

	public float EffectiveStaticModifierForBackwardWheels => 0f;

	public float EffectiveStaticLoadOnForwardWheel => 0f;

	public float EffectiveStaticLoadOnBackwardWheel => 0f;

	public float EffectiveStaticMassOnForwardWheel => 0f;

	public float EffectiveStaticMassOnBackwardWheel => 0f;

	public VehicleSeatTypeDescription SeatsType => null;

	public ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Seats => null;

	public VehicleSeatSlotDescription DriverSlot => null;

	public TransformHitBoxDescription HitBox => null;

	public Vector3 CenterOfMassToPivotOffsetInLocalSpace => default;

	public Vector3 PivotToCenterOfMassOffsetInLocalSpace => default;

	public Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace => default;

	public Vector3 MainRotorLocalPositionRelativeToCenterOfMass => default;

	public Vector3 MainRotorLocalPositionRelativeToPivot => default;

	public float Gravity => 0f;

	public Vector3 GravityForce => default;

	public float MaxLinearVelocity => 0f;

	public Func<HelicopterHandlingDescription> HandlingFunc { get; }

	public HelicopterHandlingDescription Handling => null;

	public Func<HelicopterWheelsBaseDescription> WheelsBaseFunc { get; }

	public HelicopterWheelsBaseDescription WheelsBase => null;

	public Func<VehicleDrownPointsDescription> DrownPointsFunc { get; }

	public VehicleDrownPointsDescription DrownPoints => null;

	public Func<HelicopterInteractionPointsDescription> InteractionPointsDescriptionFunc { get; }

	public HelicopterInteractionPointsDescription InteractionPointsDescription => null;

	public bool HasTrunk => false;

	public Vector3 TrunkLocalPosition => default;

	public float VerticalDistanceFromPivotToGroundInRest => 0f;

	public float HeightFromGroundInRest => 0f;

	public float VerticalLocalCenterFromGroundInRestRelativeToPivot => 0f;

	public bool CanRefillCopAmmo => false;

	public IReadOnlyList<VehicleWheelDescription> Wheels => null;

	public VehicleWheelDescription FlWheel => null;

	public VehicleWheelDescription FrWheel => null;

	public VehicleWheelDescription BlWheel => null;

	public VehicleWheelDescription BrWheel => null;

	public HelicopterDescription(string id, int index, Lazy<VehicleSeatsDescription> seatsDescriptionLazy, Func<VehicleCollidersDescription> collidersDescriptionFunc, Func<HelicopterRotorsDescription> rotorsDescriptionFunc, Func<HelicopterPhysicsDescription> physicsDescriptionFunc, Func<VehicleInteractDescription> interactFunc, VehicleGroupType groupType, Func<HelicopterHandlingDescription> handlingFunc, Func<HelicopterSlotDescription> helicopterSlotFunc, bool availableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, Func<HelicopterWheelsBaseDescription> wheelsBaseFunc, Func<VehicleSuspensionDescription> suspensionFunc, Func<HelicopterChassisDescription> chassisFunc, Func<HelicopterInteractionPointsDescription> interactionPointsDescriptionFunc, Func<VehicleDrownPointsDescription> drownPointsFunc, bool isHidden, Func<VehicleEngineDescription> engineFunc, int compensationCryptoCoins = 0)
		: base(null, 0)
	{
	}

	private Vector3 CalculatePivotToCenterOfMassOffsetInLocalSpace(HelicopterPhysicsDescription physicsDescription, HelicopterRotorsDescription rotorsDescription)
	{
		return default;
	}

	private HelicopterPhysics CalculateHelicopterPhysics()
	{
		return null;
	}
}
