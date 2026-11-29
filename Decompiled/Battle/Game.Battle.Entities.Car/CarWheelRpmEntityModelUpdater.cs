using System.Numerics;
using Framework.Core.Now;
using Game.Battle.Car;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Car.Wheel;
using Models.Models.CarDriveInput;
using Models.Models.CarUpgradesSlots;
using Models.Models.VehicleSuspensionSettings;
using Models.References.Car;

namespace Game.Battle.Entities.Car;

public class CarWheelRpmEntityModelUpdater : LODUpdater
{
	private readonly CarClientModel _clientModel;

	private readonly CarDescription _carDescription;

	private readonly VehicleSuspensionSettingsModel _suspensionSettings;

	private readonly CarUpgradesSlotsModel _upgradesSlots;

	private readonly CarViewDescription _viewDescription;

	private readonly ISetNow _now;

	public CarWheelRpmEntityModelUpdater(CarClientModel clientModel, CarDescription carDescription, VehicleSuspensionSettingsModel suspensionSettings, CarUpgradesSlotsModel upgradesSlots, CarViewDescription viewDescription, ISetNow now)
	{
	}

	protected override void InnerUpdate()
	{
	}

	protected override void InnerStart()
	{
	}

	protected override void InnerStop()
	{
	}

	private float CalculateAxleRpm(CarDriveInputModel driveInput, CarAxleClientModel axleClientModel, in Vector3 carWorldLinearVelocity, float wheelRadius, bool isForward)
	{
		return 0f;
	}

	private float GetRpmByTime(CarAxleClientModel axleClientModel)
	{
		return 0f;
	}
}
