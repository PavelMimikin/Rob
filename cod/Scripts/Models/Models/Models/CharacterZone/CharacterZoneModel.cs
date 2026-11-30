using System.Collections.Generic;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.CharacterZone
{
	public class CharacterZoneModel
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly List<PhysicsBodyId> _touches;

		public CharacterZoneModel(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public bool HasCriminalsInsideZone(PhysicsBodyId zoneTriggerBodyId, out int criminalEntityId)
		{
			criminalEntityId = default(int);
			return false;
		}

		private bool IsVehicleCriminal(VehicleModel vehicle, out int criminalEntityId)
		{
			criminalEntityId = default(int);
			return false;
		}

		private bool IsBattleCharacterCriminal(BattleCharacterModel battleCharacter)
		{
			return false;
		}

		private bool IsBattleCharacterCop(BattleCharacterModel battleCharacter)
		{
			return false;
		}

		public void TakeCharactersInsideZone(PhysicsBodyId zoneTriggerBodyId, IEventsSet<int> criminalCharacterIds, out bool hasCops)
		{
			hasCops = default(bool);
		}
	}
}
