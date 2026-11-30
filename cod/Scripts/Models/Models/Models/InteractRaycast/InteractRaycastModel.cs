using System.Collections.Generic;
using System.Numerics;
using Models.Models.BattleCharacterCamera;
using Models.Models.InteractEntity;
using Models.Models.LookDirection;
using Models.Models.PhysicsScene;
using Models.Models.PositionModel;
using Models.Models.Raycast;
using Models.Models.SphereCast;
using Models.Physics.PhysicsBodies;

namespace Models.Models.InteractRaycast
{
	public class InteractRaycastModel
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly RaycastModel _raycastModel;

		private readonly SphereCastModel _sphereCastModel;

		public InteractRaycastModel(PhysicsSceneModel physicsSceneModel, RaycastModel raycastModel, SphereCastModel sphereCastModel)
		{
		}

		public bool CheckRaycast(long now, IPositionModel positionModel, LookDirectionModel lookDirectionModel, IInteractEntityModel interactEntityModel, BattleCharacterCameraModel camera)
		{
			return false;
		}

		public bool CheckRaycast(long now, IPositionModel positionModel, LookDirectionModel lookDirectionModel, IInteractEntityModel interactEntityModel, BattleCharacterCameraModel camera, out Vector3 contactPosition, out PhysicsBodyId contactBodyId)
		{
			contactPosition = default(Vector3);
			contactBodyId = default(PhysicsBodyId);
			return false;
		}

		public bool CheckRaycast(long now, IPositionModel positionModel, LookDirectionModel lookDirectionModel, BattleCharacterCameraModel camera, Vector3 interactEntityPosition, HashSet<PhysicsBodyId> ignoreBodies, out Vector3 contactPosition, out PhysicsBodyId contactBodyId)
		{
			contactPosition = default(Vector3);
			contactBodyId = default(PhysicsBodyId);
			return false;
		}

		public Vector3 GetCameraPosition(long now, IPositionModel positionModel, LookDirectionModel lookDirectionModel, BattleCharacterCameraModel camera)
		{
			return default(Vector3);
		}
	}
}
