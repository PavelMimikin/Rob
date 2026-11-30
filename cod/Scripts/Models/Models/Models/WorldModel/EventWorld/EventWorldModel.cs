using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.OccupiedCharacterSlots;
using Models.Models.Vehicle;

namespace Models.Models.WorldModel.EventWorld
{
	public class EventWorldModel
	{
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		private readonly ReadOnly.Dictionary<int, VehicleModel> _vehicles;

		private readonly OccupiedCharacterSlotsModel _occupiedCharacterSlotsModel;

		public EventWorldModel(ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters, ReadOnly.Dictionary<int, VehicleModel> vehicles, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel)
		{
		}

		public bool TryGetBattleCharacterByEventInitiator(int initiatorEntityId, out BattleCharacterModel battleCharacterModel)
		{
			battleCharacterModel = null;
			return false;
		}
	}
}
