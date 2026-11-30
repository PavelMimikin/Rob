using System;
using System.Numerics;
using System.Runtime.CompilerServices;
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

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<VehicleSeatsDescription> _003CSeatsFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleCollidersDescription> _003CCollidersDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarSteeringDescription> _003CSteeringFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarTireFrictionDescription> _003CTireFrictionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleSuspensionDescription> _003CSuspensionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarTransmissionDescription> _003CTransmissionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleInteractDescription> _003CInteractFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarSlotDescription> _003CCarSlotFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarPhysicsDragDescription> _003CPhysicsDragFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarPhysicsDescription> _003CPhysicsDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarBonnetToTrunkCollisionDescription> _003CBonnetToTrunkCollisionDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarWheelsBaseDescription> _003CWheelsBaseDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarHandlingDescription> _003CHandlingDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarInteractionPointsDescription> _003CInteractionPointsDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarBurnoutDescription> _003CBurnoutFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarUpgradesDescription> _003CUpgradesFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleDrownPointsDescription> _003CDrownPointsFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleEngineDescription> _003CEngineFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PoliceCarTrunkDescription> _003CPoliceCarTrunkFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CAvailableOnStart_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoinsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCompensationCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CImprisonmentYearsRequired_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleGroupType _003CGroupType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		private CarPhysics _physics;

		private CarHandling _handling;

		private CarWheels _wheels;

		public Func<VehicleSeatsDescription> SeatsFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSeatsFunc_003Ek__BackingField;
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

		public Func<CarSteeringDescription> SteeringFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringFunc_003Ek__BackingField;
			}
		}

		public Func<CarTireFrictionDescription> TireFrictionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTireFrictionFunc_003Ek__BackingField;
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

		public Func<CarTransmissionDescription> TransmissionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTransmissionFunc_003Ek__BackingField;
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

		public Func<CarSlotDescription> CarSlotFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSlotFunc_003Ek__BackingField;
			}
		}

		public Func<CarPhysicsDragDescription> PhysicsDragFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsDragFunc_003Ek__BackingField;
			}
		}

		public Func<CarPhysicsDescription> PhysicsDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsDescriptionFunc_003Ek__BackingField;
			}
		}

		public Func<CarBonnetToTrunkCollisionDescription> BonnetToTrunkCollisionDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBonnetToTrunkCollisionDescriptionFunc_003Ek__BackingField;
			}
		}

		public Func<CarWheelsBaseDescription> WheelsBaseDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelsBaseDescriptionFunc_003Ek__BackingField;
			}
		}

		public Func<CarHandlingDescription> HandlingDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlingDescriptionFunc_003Ek__BackingField;
			}
		}

		public Func<CarInteractionPointsDescription> InteractionPointsDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractionPointsDescriptionFunc_003Ek__BackingField;
			}
		}

		public CarInteractionPointsDescription InteractionPointsDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CarBurnoutDescription> BurnoutFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutFunc_003Ek__BackingField;
			}
		}

		public Func<CarUpgradesDescription> UpgradesFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesFunc_003Ek__BackingField;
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

		public Func<VehicleEngineDescription> EngineFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineFunc_003Ek__BackingField;
			}
		}

		public Func<PoliceCarTrunkDescription> PoliceCarTrunkFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceCarTrunkFunc_003Ek__BackingField;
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

		public VehicleGroupType GroupType
		{
			[CompilerGenerated]
			get
			{
				return _003CGroupType_003Ek__BackingField;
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

		public CarSlotDescription CarSlot
		{
			get
			{
				return null;
			}
		}

		public PoliceCarTrunkDescription PoliceCarTrunk
		{
			get
			{
				return null;
			}
		}

		public CarBonnetToTrunkCollisionDescription BonnetToTrunkCollisionDescription
		{
			get
			{
				return null;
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

		public bool HasTrunk
		{
			get
			{
				return false;
			}
		}

		public bool HasUpgradesSlots
		{
			get
			{
				return false;
			}
		}

		public bool HasSiren
		{
			get
			{
				return false;
			}
		}

		public bool CanRefillCopAmmo
		{
			get
			{
				return false;
			}
		}

		public bool CanTurnAnotherCarWheelsInBonnetToTrunkCollision
		{
			get
			{
				return false;
			}
		}

		public bool WheelsCanBeTurnedInBonnetToTrunkCollision
		{
			get
			{
				return false;
			}
		}

		public VehicleSuspensionDescription Suspension
		{
			get
			{
				return null;
			}
		}

		public CarTireFrictionDescription TireFriction
		{
			get
			{
				return null;
			}
		}

		public CarSteeringDescription Steering
		{
			get
			{
				return null;
			}
		}

		public CarTransmissionDescription Transmission
		{
			get
			{
				return null;
			}
		}

		public CarPhysicsDragDescription PhysicsDrag
		{
			get
			{
				return null;
			}
		}

		public CarBurnoutDescription Burnout
		{
			get
			{
				return null;
			}
		}

		public CarUpgradesDescription Upgrades
		{
			get
			{
				return null;
			}
		}

		public VehicleEngineDescription Engine
		{
			get
			{
				return null;
			}
		}

		public VehicleDrownPointsDescription DrownPoints
		{
			get
			{
				return null;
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

		public VehicleInteractDescription Interact
		{
			get
			{
				return null;
			}
		}

		public InteractDescription InteractDescription
		{
			get
			{
				return null;
			}
		}

		public Vector3 TrunkLocalPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public InteractDescription TrunkInteractDescription
		{
			get
			{
				return null;
			}
		}

		public Vector3 HoodLocalPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public InteractDescription HoodInteractDescription
		{
			get
			{
				return null;
			}
		}

		public Vector3 UndercarriageLocalPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public InteractDescription UndercarriageInteractDescription
		{
			get
			{
				return null;
			}
		}

		public CarPhysics Physics
		{
			get
			{
				return null;
			}
		}

		public CarHandling Handling
		{
			get
			{
				return null;
			}
		}

		public CarWheels Wheels
		{
			get
			{
				return null;
			}
		}

		public CarDescription(string id, int index, Func<VehicleSeatsDescription> seatsFunc, Func<VehicleCollidersDescription> collidersDescriptionFunc, Func<CarSteeringDescription> steeringFunc, Func<CarTireFrictionDescription> tireFrictionFunc, Func<VehicleSuspensionDescription> suspensionFunc, bool availableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, Func<CarTransmissionDescription> transmissionFunc, Func<VehicleInteractDescription> interactFunc, VehicleGroupType groupType, Func<CarSlotDescription> carSlotFunc, Func<CarPhysicsDragDescription> physicsDragFunc, Func<CarPhysicsDescription> physicsDescriptionFunc, Func<CarBonnetToTrunkCollisionDescription> bonnetToTrunkCollisionDescriptionFunc, Func<CarWheelsBaseDescription> wheelsBaseDescriptionFunc, Func<CarHandlingDescription> handlingDescriptionFunc, Func<CarInteractionPointsDescription> interactionPointsDescriptionFunc, Func<CarBurnoutDescription> burnoutFunc, Func<CarUpgradesDescription> upgradesFunc, Func<VehicleDrownPointsDescription> drownPointsFunc, bool isHidden, Func<VehicleEngineDescription> engineFunc, Func<PoliceCarTrunkDescription> policeCarTrunkFunc = null, int compensationCryptoCoins = 0)
			: base(null, 0)
		{
		}
	}
}
