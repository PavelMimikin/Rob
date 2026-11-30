using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsScene;
using Models.Models.VehicleSeats;

namespace Models.Systems
{
	public class ClientHelicopterControllerApplyHelicopterInputByDriverSystem : HelicopterControllerApplyHelicopterInputByDriverSystem
	{
		public ClientHelicopterControllerApplyHelicopterInputByDriverSystem(PhysicsSceneModel physicsSceneModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
			: base(null, null)
		{
		}

		protected override void UpdateImmunitiesDueToInputInVehicle(VehicleSeatsModel vehicleSeatsModel, long now, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
		{
		}
	}
}
