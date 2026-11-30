using System.Numerics;
using ClientCore.Prediction;
using Core.Updater;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsScene;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class BattleCharacterPhysicsPredictionPositionUpdater : IUpdater
	{
		private readonly PredictionSimulationModel _predictionSimulationModel;

		private readonly BattleCharacterModel _simulatedModel;

		private readonly SetMovementModel _setMovement;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private Vector3 _physicsPredictionOffset;

		private const float _correctionSpeed = 0.3f;

		public BattleCharacterPhysicsPredictionPositionUpdater(PredictionSimulationModel predictionSimulationModel, BattleCharacterModel simulatedModel, SetMovementModel setMovement, PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Update()
		{
		}
	}
}
