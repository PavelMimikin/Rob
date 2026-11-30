using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.PhysicsScene;
using Models.Physics.Collections.Data;
using Models.Physics.Utils.SpecialCollisionsData;

namespace Models.Systems
{
	public class CarVsCarCollisionServerSystem : CarVsCarCollisionSystem
	{
		public CarVsCarCollisionServerSystem(ReadOnly.Dictionary<int, BattleCharacterModel> characters, PhysicsSceneModel physicsSceneModel, PhysicsLinkedListData<CarVsCarSpecialCollisionData> carVsCarSpecialCollisions)
			: base(null, null, null)
		{
		}

		protected override bool IsCanApplyTurnWheelsBonnetToTrunkCollisionEffect(CarModel carWithTrunk)
		{
			return false;
		}
	}
}
