using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarDriveInput;
using Models.Models.CarUpgradesSettings;
using Models.Models.CarUpgradesSlots;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.References.Car;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "transformTickData", "stateTickData", "driveInput", "carDescription", "upgradesSettings", "upgradesSlots" })]
	public class CarControllerMovementStateSystem : System<ValueTuple<PhysicsBodyId, VehicleTransformTickDataModel, CarStateTickDataModel, CarDriveInputModel, CarDescription, CarUpgradesSettingsModel, CarUpgradesSlotsModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private const float _driftingEps = 0.001f;

		public CarControllerMovementStateSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private static string BuildLogForNotFiniteLinearVelocityAlongZ(CarDescription carDescription, Span<float> transformMatrix, [In][IsReadOnly] ref RigidBodyData body, float linearVelocityAlongZ)
		{
			return null;
		}

		private float GetSignedMaxLinearVelocityAlongZ(CarDriveInputModel driveInput, float linearVelocityAlongZ, float forwardMaxVelocity, float backwardMaxVelocity)
		{
			return 0f;
		}

		private float GetMaxLinearVelocityAlongZ(float linearVelocityAlongZ, float forwardMaxVelocity, float backwardMaxVelocity)
		{
			return 0f;
		}
	}
}
