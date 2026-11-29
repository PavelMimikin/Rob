using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarSteering;
using Models.Models.CarSteeringInput;
using Models.Models.CarSteeringSettings;
using Models.Models.TickDataModels.Car;

namespace Models.Systems;

public class CarSteeringSystem : System<(CarSteeringInputModel steeringInput, CarSteeringModel steering, CarSteeringSettingsModel steeringSettings, CarStateTickDataModel stateTickData, CarBurnoutTickDataModel burnoutTickData)>
{
	private const float _eps = 0.0001f;

	private readonly float _tickDeltaTime;

	public CarSteeringSystem(float tickDeltaTime)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private float GetTargetSteeringAngle(CarSteeringInputModel steeringInput, CarSteeringModel steering, CarSteeringSettingsModel steeringSettings, CarStateTickDataModel stateTickData, CarBurnoutTickDataModel burnoutTickData)
	{
		return 0f;
	}

	private float GetSteeringSpeed(CarSteeringSettingsModel steeringSettings, CarStateTickDataModel stateTickData, CarBurnoutTickDataModel burnoutTickData)
	{
		return 0f;
	}
}
