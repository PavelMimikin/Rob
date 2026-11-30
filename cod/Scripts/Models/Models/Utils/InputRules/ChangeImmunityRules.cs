using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterHoldingCell;
using Models.Models.CharacterImmuneState;
using Models.Models.VehicleSeats;

namespace Models.Utils.InputRules
{
	public static class ChangeImmunityRules
	{
		public static bool CanInputAffectImmunity(long now, CharacterImmuneStateModel immuneModel, BattleCharacterHoldingCellModel holdingCellModel)
		{
			return false;
		}

		public static void UpdateImmunityDueToInput(long now, CharacterImmuneStateModel immuneModel, BattleCharacterHoldingCellModel holdingCellModel)
		{
		}

		public static void RemoveImmunityDueToAttack(CharacterImmuneStateModel immuneModel, BattleCharacterHoldingCellModel holdingCellModel)
		{
		}

		public static void UpdateImmunitiesDueToInputInVehicle(VehicleSeatsModel vehicleSeatsModel, long now, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
		{
		}
	}
}
