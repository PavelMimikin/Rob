using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.PhysicsScene;
using Models.Physics.Collections.Data;
using Models.Physics.Utils.SpecialCollisionsData;
using Models.Systems;

namespace ClientCore.Systems
{
	public class CarVsCarCollisionClientSystem : CarVsCarCollisionSystem
	{
		private readonly ReadOnly.Dictionary<int, CarModel> _predictedCars;

		public CarVsCarCollisionClientSystem(ReadOnly.Dictionary<int, BattleCharacterModel> characters, PhysicsSceneModel physicsSceneModel, PhysicsLinkedListData<CarVsCarSpecialCollisionData> carVsCarSpecialCollisions, ReadOnly.Dictionary<int, CarModel> predictedCars)
			: base(null, null, null)
		{
		}

		protected override bool IsCanApplyTurnWheelsBonnetToTrunkCollisionEffect(CarModel carWithTrunk)
		{
			return false;
		}
	}
}
