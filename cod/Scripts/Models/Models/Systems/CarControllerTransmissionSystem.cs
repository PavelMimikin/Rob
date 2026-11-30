using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarDriveInput;
using Models.Models.CarTransmission;
using Models.Models.CarTransmissionSettings;
using Models.Models.CarUpgradesSettings;
using Models.Models.CarUpgradesSlots;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;
using Models.References.Car.CarTypes;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "handling", "transmission", "transmissionSettings", "upgradesSettings", "upgradesSlots", "driveInput", "sleepTickData", null })]
	public class CarControllerTransmissionSystem : System<ValueTuple<PhysicsBodyId, CarHandling, CarTransmissionModel, CarTransmissionSettingsModel, CarUpgradesSettingsModel, CarUpgradesSlotsModel, CarDriveInputModel, ValueTuple<VehicleSleepTickDataModel>>>
	{
		private enum TransmissionCommand
		{
			Null = 0,
			StartShiftGear = 1,
			InstantShiftGear = 2
		}

		private readonly PhysicsSceneModel _physicsSceneModel;

		public CarControllerTransmissionSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private TransmissionCommand GetTransmissionCommand(long now, PhysicsBodyId bodyId, CarDriveInputModel driveInput, CarHandling handling, CarTransmissionModel transmission, CarTransmissionSettingsModel transmissionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return TransmissionCommand.Null;
		}

		private void StartShiftGearProcess(long now, CarTransmissionModel transmission)
		{
		}

		private void ShiftGearProcess(long now, PhysicsBodyId bodyId, CarDriveInputModel driveInput, CarHandling handling, CarTransmissionModel transmission, CarTransmissionSettingsModel transmissionSettings)
		{
		}

		private void ShiftGearAction(PhysicsBodyId bodyId, CarDriveInputModel driveInput, CarHandling handling, CarTransmissionModel transmission, CarTransmissionSettingsModel transmissionSettings)
		{
		}
	}
}
