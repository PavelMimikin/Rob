using Models.Models.BattleCharacter;
using Models.Models.Vehicle;

namespace Models.Physics.Utils.SpecialCollisionsData
{
	public struct VehicleVsCharacterSpecialCollisionData
	{
		public VehicleModel Vehicle;

		public BattleCharacterModel BattleCharacter;

		public int BroadPhaseContactId;

		public bool Inverted;
	}
}
