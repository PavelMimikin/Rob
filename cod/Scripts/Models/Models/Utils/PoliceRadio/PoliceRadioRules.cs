using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.References.Location;

namespace Models.Utils.PoliceRadio
{
	public static class PoliceRadioRules
	{
		public static bool CanSeeKillLogs(BattleCharacterModel character, ReadOnly.Dictionary<int, CarModel> cars, LocationDescription location)
		{
			return false;
		}

		public static bool HasPoliceRadio(BattleCharacterModel character, ReadOnly.Dictionary<int, CarModel> cars)
		{
			return false;
		}

		private static bool HasPoliceRadioItem(BattleCharacterModel character)
		{
			return false;
		}

		private static bool IsInVehicleWithPoliceRadio(BattleCharacterModel character, ReadOnly.Dictionary<int, CarModel> cars)
		{
			return false;
		}
	}
}
