using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Car.Transmission;
using Models.References.Car.Upgrades;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Trunk;
using Models.References.Vehicle.Water;

namespace Models.ReferencesProject.Descriptions.Car
{
	public static class CarDescriptions
	{
		private static readonly Enum<CarDescription> _enum;

		[CompilerGenerated]
		private static readonly CarDescription _003CPoliceCar_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CPoliceLonghornWild_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CPoliceLonghornOutrider_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_10_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouSpark_11_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouTensa_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouTensa_2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouTensa_3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouTensa_4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouTensa_5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouTensa_6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouTensa_7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouTensa_8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CFukurouTensa_9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornTitan_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornTitan_2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornTitan_3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornTitan_4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornTitan_5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornTitan_6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornTitan_7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornWild_10_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornVan_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornVan_2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornVan_3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornVan_4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornVan_5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornVan_6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornVan_7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornVan_8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CLonghornVan_9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalE_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalE_2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalE_3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalE_4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalE_5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalE_6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalE_7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalE_8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalE_9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalJ_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalJ_2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalJ_3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalJ_4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalJ_5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalJ_6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalJ_7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalJ_8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CRoyalJ_9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CBulettiSoltempra_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CBulettiSoltempra_2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CBulettiSoltempra_3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CBulettiSoltempra_4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CBulettiSoltempra_5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CBulettiSoltempra_6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CBulettiSoltempra_7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CBulettiSoltempra_8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarDescription _003CBulettiSoltempra_9_003Ek__BackingField;

		public static ReadOnlyEnum<CarDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CarDescription PoliceCar_1
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceCar_1_003Ek__BackingField;
			}
		}

		public static CarDescription PoliceLonghornWild_1
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceLonghornWild_1_003Ek__BackingField;
			}
		}

		public static CarDescription PoliceLonghornOutrider_1
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceLonghornOutrider_1_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_1
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_1_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_2
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_2_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_3
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_3_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_4
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_4_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_5
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_5_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_6
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_6_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_7
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_7_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_8
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_8_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_9
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_9_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_10
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_10_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouSpark_11
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_11_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouTensa_1
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_1_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouTensa_2
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_2_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouTensa_3
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_3_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouTensa_4
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_4_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouTensa_5
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_5_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouTensa_6
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_6_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouTensa_7
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_7_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouTensa_8
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_8_003Ek__BackingField;
			}
		}

		public static CarDescription FukurouTensa_9
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_9_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornTitan_1
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornTitan_1_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornTitan_2
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornTitan_2_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornTitan_3
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornTitan_3_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornTitan_4
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornTitan_4_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornTitan_5
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornTitan_5_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornTitan_6
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornTitan_6_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornTitan_7
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornTitan_7_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_1
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_1_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_2
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_2_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_3
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_3_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_4
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_4_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_5
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_5_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_6
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_6_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_7
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_7_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_8
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_8_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_9
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_9_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornWild_10
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_10_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornVan_1
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_1_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornVan_2
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_2_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornVan_3
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_3_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornVan_4
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_4_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornVan_5
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_5_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornVan_6
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_6_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornVan_7
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_7_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornVan_8
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_8_003Ek__BackingField;
			}
		}

		public static CarDescription LonghornVan_9
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_9_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalE_1
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_1_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalE_2
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_2_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalE_3
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_3_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalE_4
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_4_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalE_5
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_5_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalE_6
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_6_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalE_7
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_7_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalE_8
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_8_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalE_9
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_9_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalJ_1
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_1_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalJ_2
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_2_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalJ_3
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_3_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalJ_4
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_4_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalJ_5
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_5_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalJ_6
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_6_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalJ_7
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_7_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalJ_8
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_8_003Ek__BackingField;
			}
		}

		public static CarDescription RoyalJ_9
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_9_003Ek__BackingField;
			}
		}

		public static CarDescription BulettiSoltempra_1
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_1_003Ek__BackingField;
			}
		}

		public static CarDescription BulettiSoltempra_2
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_2_003Ek__BackingField;
			}
		}

		public static CarDescription BulettiSoltempra_3
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_3_003Ek__BackingField;
			}
		}

		public static CarDescription BulettiSoltempra_4
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_4_003Ek__BackingField;
			}
		}

		public static CarDescription BulettiSoltempra_5
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_5_003Ek__BackingField;
			}
		}

		public static CarDescription BulettiSoltempra_6
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_6_003Ek__BackingField;
			}
		}

		public static CarDescription BulettiSoltempra_7
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_7_003Ek__BackingField;
			}
		}

		public static CarDescription BulettiSoltempra_8
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_8_003Ek__BackingField;
			}
		}

		public static CarDescription BulettiSoltempra_9
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_9_003Ek__BackingField;
			}
		}

		private static CarDescription New(string id, VehicleSeatsDescription seats, VehicleCollidersDescription collidersDescription, CarSteeringDescription steering, CarTireFrictionDescription tireFriction, VehicleSuspensionDescription suspension, bool availableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, CarTransmissionDescription transmission, VehicleInteractDescription interact, VehicleGroupType groupType, Func<CarSlotDescription> carSlotFunc, CarPhysicsDragDescription physicsDrag, CarPhysicsDescription physicsDescription, CarBonnetToTrunkCollisionDescription bonnetToTrunkCollisionDescription, CarWheelsBaseDescription wheelsBaseDescription, CarHandlingDescription handlingDescription, CarInteractionPointsDescription interactionPointsDescription, CarBurnoutDescription burnout, CarUpgradesDescription upgrades, VehicleDrownPointsDescription drownPoints, bool isHidden, VehicleEngineDescription engine, PoliceCarTrunkDescription policeCarTrunk = null, int compensationCryptoCoins = 0)
		{
			return null;
		}
	}
}
