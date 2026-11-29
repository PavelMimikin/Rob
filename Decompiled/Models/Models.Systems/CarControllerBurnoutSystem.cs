using System;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarBurnoutInput;
using Models.Models.CarBurnoutSettings;
using Models.Models.CarSteering;
using Models.Models.CarSteeringSettings;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.References.Car;

namespace Models.Systems;

public class CarControllerBurnoutSystem : System<(PhysicsBodyId bodyId, CarDescription description, CarBurnoutSettingsModel burnoutSettings, VehicleTransformTickDataModel transformTickData, VehicleSleepTickDataModel sleepTickData, CarBurnoutTickDataModel burnoutTickData, IPrimitiveModel<bool> burnout, CarBurnoutInputModel burnoutInput, CarSteeringModel steering, CarSteeringSettingsModel steeringSettings, (VehicleWheelGroundTickDataModel, CarWheelBurnoutStateTickDataModel, VehicleWheelLinkTickDataModel)[] wheels, bool isPartialPrediction)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private readonly VehicleWheelGroundTickDataModel[] _wheelsGroundTickData;

	public CarControllerBurnoutSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private void EnableBurnoutState(IPrimitiveModel<bool> burnout, CarBurnoutTickDataModel burnoutTickData, bool isPartialPrediction, int rotationAxisWheelIndex, int rotationAxisPairWheelIndex)
	{
	}

	private void DisableBurnoutState(IPrimitiveModel<bool> burnout, CarBurnoutTickDataModel burnoutTickData, bool isPartialPrediction)
	{
	}

	private void SetBurnoutState(IPrimitiveModel<bool> burnout, CarBurnoutTickDataModel burnoutTickData, bool isPartialPrediction, bool value, int rotationAxisWheelIndex, int rotationAxisPairWheelIndex)
	{
	}

	private ReadOnlySpan<VehicleWheelGroundTickDataModel> GetWheelsGroundTickData((VehicleWheelGroundTickDataModel, CarWheelBurnoutStateTickDataModel, VehicleWheelLinkTickDataModel)[] wheels)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private bool IsCarAvailableToBurnout(ref RigidBodyData body, CarBurnoutSettingsModel burnoutSettings, CarBurnoutTickDataModel burnoutTickData, ReadOnlySpan<VehicleWheelGroundTickDataModel> wheelsGroundTickData)
	{
		return false;
	}

	private bool IsCarVelocitiesAvailableToBurnout(ref RigidBodyData body, CarBurnoutSettingsModel burnoutSettings, CarBurnoutTickDataModel burnoutTickData)
	{
		return false;
	}

	private float GetCollisionMod(PhysicsBodyId bodyId, Span<float> bodyTransformMatrix, float steeringAngle, int rotationAxisWheelIndex)
	{
		return 0f;
	}
}
