using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HelicopterHandlingSettings;
using Models.Models.HelicopterRotationInput;
using Models.Models.HelicopterThrustInput;
using Models.Models.HelicopterTiltInput;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Helicopter;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.VehicleEngine;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.References.Helicopter;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "transformTickData", "stateTickData", "engine", "description", "handlingSettings", "thrustInput", "tiltInput", "rotationInput", "sleepTickData",
		null, null, null
	})]
	public class HelicopterControllerHandlingSystem : System<ValueTuple<PhysicsBodyId, VehicleTransformTickDataModel, HelicopterStateTickDataModel, VehicleEngineModel, HelicopterDescription, HelicopterHandlingSettingsModel, HelicopterThrustInputModel, ValueTuple<HelicopterTiltInputModel, HelicopterRotationInputModel, VehicleSleepTickDataModel>>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public HelicopterControllerHandlingSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void ApplyLinearDamping(ref RigidBodyData body, HelicopterHandlingSettingsModel handlingSettings)
		{
		}

		private void ApplyThrustForces(long now, VehicleEngineModel engine, HelicopterHandlingSettingsModel handlingSettings, HelicopterDescription description, Span<float> transformMatrix, HelicopterThrustInputModel thrustInput, PhysicsBodyId bodyId, ref RigidBodyData body, HelicopterHandlingState handlingState)
		{
		}

		private Vector3 CalculateCruiseAcceleration(long now, VehicleEngineModel engine, HelicopterHandlingSettingsModel handlingSettings, HelicopterDescription description, Span<float> transformMatrix, HelicopterHandlingState handlingState)
		{
			return default(Vector3);
		}

		private Vector3 CalculateThrustAcceleration(HelicopterThrustInputModel thrustInput, HelicopterHandlingSettingsModel handlingSettings, HelicopterDescription description, Span<float> transformMatrix, ref RigidBodyData body, HelicopterHandlingState handlingState)
		{
			return default(Vector3);
		}

		private float CalculateThrustAccelerationModifierByMaxVerticalVelocities(float thrust, Span<float> transformMatrix, ref RigidBodyData body, HelicopterHandlingSettingsModel handlingSettings)
		{
			return 0f;
		}

		private float CalculateThrustModifierByHeight(Span<float> transformMatrix, HelicopterHandlingSettingsModel handlingSettings)
		{
			return 0f;
		}

		private void ApplyTiltForces(HelicopterHandlingSettingsModel handlingSettings, HelicopterTiltInputModel tiltInput, Span<float> transformMatrix, PhysicsBodyId bodyId, HelicopterHandlingState handlingState)
		{
		}

		private void ApplyRotationForces(HelicopterHandlingSettingsModel handlingSettings, HelicopterRotationInputModel rotationInput, Span<float> transformMatrix, PhysicsBodyId bodyId, ref RigidBodyData body, HelicopterHandlingState handlingState)
		{
		}

		private void ApplyAngularResistance(HelicopterHandlingSettingsModel handlingSettings, Span<float> transformMatrix, ref RigidBodyData body, HelicopterHandlingState handlingState)
		{
		}
	}
}
