using System;
using System.Numerics;
using Framework.Core.Collections;
using Models.References.Car.CarTypes;
using Models.References.Car.Transmission;
using Models.References.Car.Upgrades;
using Models.References.Interact;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Trunk;
using Models.References.Vehicle.Water;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarDescription : MyEnumItem
{
	private CarPhysics _physics;

	private CarHandling _handling;

	private CarWheels _wheels;

	public Func<VehicleSeatsDescription> SeatsFunc { get; }

	public Func<VehicleCollidersDescription> CollidersDescriptionFunc { get; }

	public Func<CarSteeringDescription> SteeringFunc { get; }

	public Func<CarTireFrictionDescription> TireFrictionFunc { get; }

	public Func<VehicleSuspensionDescription> SuspensionFunc { get; }

	public Func<CarTransmissionDescription> TransmissionFunc { get; }

	public Func<VehicleInteractDescription> InteractFunc { get; }

	public Func<CarSlotDescription> CarSlotFunc { get; }

	public Func<CarPhysicsDragDescription> PhysicsDragFunc { get; }

	public Func<CarPhysicsDescription> PhysicsDescriptionFunc { get; }

	public Func<CarBonnetToTrunkCollisionDescription> BonnetToTrunkCollisionDescriptionFunc { get; }

	public Func<CarWheelsBaseDescription> WheelsBaseDescriptionFunc { get; }

	public Func<CarHandlingDescription> HandlingDescriptionFunc { get; }

	public Func<CarInteractionPointsDescription> InteractionPointsDescriptionFunc { get; }

	public CarInteractionPointsDescription InteractionPointsDescription => null;

	public Func<CarBurnoutDescription> BurnoutFunc { get; }

	public Func<CarUpgradesDescription> UpgradesFunc { get; }

	public Func<VehicleDrownPointsDescription> DrownPointsFunc { get; }

	public Func<VehicleEngineDescription> EngineFunc { get; }

	public Func<PoliceCarTrunkDescription> PoliceCarTrunkFunc { get; }

	public bool AvailableOnStart { get; }

	public int CryptoCoinsPrice { get; }

	public int CompensationCryptoCoins { get; }

	public int ImprisonmentYearsRequired { get; }

	public VehicleGroupType GroupType { get; }

	public bool IsHidden { get; }

	public CarSlotDescription CarSlot => null;

	public PoliceCarTrunkDescription PoliceCarTrunk => null;

	public CarBonnetToTrunkCollisionDescription BonnetToTrunkCollisionDescription => null;

	public bool HasSkinPrice => false;

	public (int cryptoCoinsPrice, int imprisonmentYearsRequired) BuyParams => default;

	public bool HasTrunk => false;

	public bool HasUpgradesSlots => false;

	public bool HasSiren => false;

	public bool CanRefillCopAmmo => false;

	public bool CanTurnAnotherCarWheelsInBonnetToTrunkCollision => false;

	public bool WheelsCanBeTurnedInBonnetToTrunkCollision => false;

	public VehicleSuspensionDescription Suspension => null;

	public CarTireFrictionDescription TireFriction => null;

	public CarSteeringDescription Steering => null;

	public CarTransmissionDescription Transmission => null;

	public CarPhysicsDragDescription PhysicsDrag => null;

	public CarBurnoutDescription Burnout => null;

	public CarUpgradesDescription Upgrades => null;

	public VehicleEngineDescription Engine => null;

	public VehicleDrownPointsDescription DrownPoints => null;

	public VehicleSeatTypeDescription SeatsType => null;

	public ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Seats => null;

	public VehicleSeatSlotDescription DriverSlot => null;

	public VehicleInteractDescription Interact => null;

	public InteractDescription InteractDescription => null;

	public Vector3 TrunkLocalPosition => default;

	public InteractDescription TrunkInteractDescription => null;

	public Vector3 HoodLocalPosition => default;

	public InteractDescription HoodInteractDescription => null;

	public Vector3 UndercarriageLocalPosition => default;

	public InteractDescription UndercarriageInteractDescription => null;

	public CarPhysics Physics => null;

	public CarHandling Handling => null;

	public CarWheels Wheels => null;

	public CarDescription(string id, int index, Func<VehicleSeatsDescription> seatsFunc, Func<VehicleCollidersDescription> collidersDescriptionFunc, Func<CarSteeringDescription> steeringFunc, Func<CarTireFrictionDescription> tireFrictionFunc, Func<VehicleSuspensionDescription> suspensionFunc, bool availableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, Func<CarTransmissionDescription> transmissionFunc, Func<VehicleInteractDescription> interactFunc, VehicleGroupType groupType, Func<CarSlotDescription> carSlotFunc, Func<CarPhysicsDragDescription> physicsDragFunc, Func<CarPhysicsDescription> physicsDescriptionFunc, Func<CarBonnetToTrunkCollisionDescription> bonnetToTrunkCollisionDescriptionFunc, Func<CarWheelsBaseDescription> wheelsBaseDescriptionFunc, Func<CarHandlingDescription> handlingDescriptionFunc, Func<CarInteractionPointsDescription> interactionPointsDescriptionFunc, Func<CarBurnoutDescription> burnoutFunc, Func<CarUpgradesDescription> upgradesFunc, Func<VehicleDrownPointsDescription> drownPointsFunc, bool isHidden, Func<VehicleEngineDescription> engineFunc, Func<PoliceCarTrunkDescription> policeCarTrunkFunc = null, int compensationCryptoCoins = 0)
		: base(null, 0)
	{
	}
}
