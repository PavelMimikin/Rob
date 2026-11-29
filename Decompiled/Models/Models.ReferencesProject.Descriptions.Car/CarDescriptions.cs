using System;
using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Car.Transmission;
using Models.References.Car.Upgrades;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Trunk;
using Models.References.Vehicle.Water;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarDescriptions
{
	private static readonly Enum<CarDescription> _enum;

	public static ReadOnlyEnum<CarDescription> Enum => null;

	public static CarDescription PoliceCar_1 { get; }

	public static CarDescription PoliceLonghornWild_1 { get; }

	public static CarDescription PoliceLonghornOutrider_1 { get; }

	public static CarDescription FukurouSpark_1 { get; }

	public static CarDescription FukurouSpark_2 { get; }

	public static CarDescription FukurouSpark_3 { get; }

	public static CarDescription FukurouSpark_4 { get; }

	public static CarDescription FukurouSpark_5 { get; }

	public static CarDescription FukurouSpark_6 { get; }

	public static CarDescription FukurouSpark_7 { get; }

	public static CarDescription FukurouSpark_8 { get; }

	public static CarDescription FukurouSpark_9 { get; }

	public static CarDescription FukurouSpark_10 { get; }

	public static CarDescription FukurouSpark_11 { get; }

	public static CarDescription FukurouTensa_1 { get; }

	public static CarDescription FukurouTensa_2 { get; }

	public static CarDescription FukurouTensa_3 { get; }

	public static CarDescription FukurouTensa_4 { get; }

	public static CarDescription FukurouTensa_5 { get; }

	public static CarDescription FukurouTensa_6 { get; }

	public static CarDescription FukurouTensa_7 { get; }

	public static CarDescription FukurouTensa_8 { get; }

	public static CarDescription FukurouTensa_9 { get; }

	public static CarDescription LonghornTitan_1 { get; }

	public static CarDescription LonghornTitan_2 { get; }

	public static CarDescription LonghornTitan_3 { get; }

	public static CarDescription LonghornTitan_4 { get; }

	public static CarDescription LonghornTitan_5 { get; }

	public static CarDescription LonghornTitan_6 { get; }

	public static CarDescription LonghornTitan_7 { get; }

	public static CarDescription LonghornWild_1 { get; }

	public static CarDescription LonghornWild_2 { get; }

	public static CarDescription LonghornWild_3 { get; }

	public static CarDescription LonghornWild_4 { get; }

	public static CarDescription LonghornWild_5 { get; }

	public static CarDescription LonghornWild_6 { get; }

	public static CarDescription LonghornWild_7 { get; }

	public static CarDescription LonghornWild_8 { get; }

	public static CarDescription LonghornWild_9 { get; }

	public static CarDescription LonghornWild_10 { get; }

	public static CarDescription LonghornVan_1 { get; }

	public static CarDescription LonghornVan_2 { get; }

	public static CarDescription LonghornVan_3 { get; }

	public static CarDescription LonghornVan_4 { get; }

	public static CarDescription LonghornVan_5 { get; }

	public static CarDescription LonghornVan_6 { get; }

	public static CarDescription LonghornVan_7 { get; }

	public static CarDescription LonghornVan_8 { get; }

	public static CarDescription LonghornVan_9 { get; }

	public static CarDescription RoyalE_1 { get; }

	public static CarDescription RoyalE_2 { get; }

	public static CarDescription RoyalE_3 { get; }

	public static CarDescription RoyalE_4 { get; }

	public static CarDescription RoyalE_5 { get; }

	public static CarDescription RoyalE_6 { get; }

	public static CarDescription RoyalE_7 { get; }

	public static CarDescription RoyalE_8 { get; }

	public static CarDescription RoyalE_9 { get; }

	public static CarDescription RoyalJ_1 { get; }

	public static CarDescription RoyalJ_2 { get; }

	public static CarDescription RoyalJ_3 { get; }

	public static CarDescription RoyalJ_4 { get; }

	public static CarDescription RoyalJ_5 { get; }

	public static CarDescription RoyalJ_6 { get; }

	public static CarDescription RoyalJ_7 { get; }

	public static CarDescription RoyalJ_8 { get; }

	public static CarDescription RoyalJ_9 { get; }

	public static CarDescription BulettiSoltempra_1 { get; }

	public static CarDescription BulettiSoltempra_2 { get; }

	public static CarDescription BulettiSoltempra_3 { get; }

	public static CarDescription BulettiSoltempra_4 { get; }

	public static CarDescription BulettiSoltempra_5 { get; }

	public static CarDescription BulettiSoltempra_6 { get; }

	public static CarDescription BulettiSoltempra_7 { get; }

	public static CarDescription BulettiSoltempra_8 { get; }

	public static CarDescription BulettiSoltempra_9 { get; }

	private static CarDescription New(string id, VehicleSeatsDescription seats, VehicleCollidersDescription collidersDescription, CarSteeringDescription steering, CarTireFrictionDescription tireFriction, VehicleSuspensionDescription suspension, bool availableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, CarTransmissionDescription transmission, VehicleInteractDescription interact, VehicleGroupType groupType, Func<CarSlotDescription> carSlotFunc, CarPhysicsDragDescription physicsDrag, CarPhysicsDescription physicsDescription, CarBonnetToTrunkCollisionDescription bonnetToTrunkCollisionDescription, CarWheelsBaseDescription wheelsBaseDescription, CarHandlingDescription handlingDescription, CarInteractionPointsDescription interactionPointsDescription, CarBurnoutDescription burnout, CarUpgradesDescription upgrades, VehicleDrownPointsDescription drownPoints, bool isHidden, VehicleEngineDescription engine, PoliceCarTrunkDescription policeCarTrunk = null, int compensationCryptoCoins = 0)
	{
		return null;
	}
}
